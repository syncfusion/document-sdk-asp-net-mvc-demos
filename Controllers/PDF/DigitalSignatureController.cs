#region Copyright Syncfusion Inc. 2001 - 2016
// Copyright Syncfusion Inc. 2001 - 2016. All rights reserved.
// Use of this code is subject to the terms of our license.
// A copy of the current license can be obtained at any time by e-mailing
// licensing@syncfusion.com. Any infringement will be prosecuted under
// applicable laws. 
#endregion
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Syncfusion.Mvc.Pdf;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Interactive;
using Syncfusion.Pdf.Parsing;
using Syncfusion.Pdf.Security;

namespace EJ2MVCSampleBrowser.Controllers.PDF
{
    public partial class PdfController : Controller
    {
        //
        // GET: /DigitalSignature/

        public ActionResult DigitalSignature()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DigitalSignature(
            string Browser,
            string password,
            string Reason,
            string Location,
            string Contact,
            string RadioButtonList2,
            string NewPDF,
            string submit,
            string Cryptographic,
            string digestAlgorithm,
            string sigAlgorithm,
            bool lockSignature = false,
            HttpPostedFileBase pdfdocument = null,
            HttpPostedFileBase certificate = null)
        {
            bool hasPdf = pdfdocument != null && pdfdocument.ContentLength > 0;
            if (hasPdf && !pdfdocument.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                ViewData["lab"] = "NOTE: Please choose a valid .pdf document.";
                return View();
            }

            bool isMldsaSelected = !string.IsNullOrEmpty(sigAlgorithm) &&
                                   !string.Equals(sigAlgorithm, "Auto", StringComparison.OrdinalIgnoreCase);

            bool hasCustomCertificate = !isMldsaSelected && certificate != null && certificate.ContentLength > 0;
            if (hasCustomCertificate)
            {
                bool validExt = certificate.FileName.EndsWith(".pfx", StringComparison.OrdinalIgnoreCase) ||
                                certificate.FileName.EndsWith(".p12", StringComparison.OrdinalIgnoreCase);
                if (!validExt)
                {
                    ViewData["lab"] = "NOTE: Please upload a valid .pfx or .p12 certificate file.";
                    return View();
                }

                if (string.IsNullOrEmpty(password))
                {
                    ViewData["lab"] = "NOTE: Please enter the password for the uploaded certificate.";
                    return View();
                }
            }

            string effectiveReason = !string.IsNullOrWhiteSpace(Reason) ? Reason.Trim() : "Signed by syncfusion";
            string effectiveContact = !string.IsNullOrWhiteSpace(Contact) ? Contact.Trim() : "syncfusion@gmail.com";
            string effectiveLocation = !string.IsNullOrWhiteSpace(Location) ? Location.Trim() : "London";
            bool isAuthor = string.Equals(RadioButtonList2, "Author", StringComparison.OrdinalIgnoreCase);

            try
            {
                PdfCertificate pdfCert;
                if (isMldsaSelected)
                {
                    pdfCert = LoadMldsaCertificate(sigAlgorithm);
                }
                else if (hasCustomCertificate)
                {
                    using (Stream certStream = certificate.InputStream)
                    {
                        pdfCert = new PdfCertificate(certStream, password);
                    }
                }
                else
                {
                    string defaultPfxPath = ResolveApplicationDataPath("PDF.pfx");
                    using (FileStream pfxFile = new FileStream(defaultPfxPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        pdfCert = new PdfCertificate(pfxFile, "password123");
                    }
                }

                string logoPath = ResolveApplicationImagePath("logo.png");
                string defaultPdfPath = ResolveApplicationDataPath("PDF Succinctly.pdf");
                if (!hasPdf && !System.IO.File.Exists(defaultPdfPath))
                {
                    ViewData["lab"] = "NOTE: Please choose a valid .pdf document.";
                    return View();
                }

                MemoryStream outputStream = new MemoryStream();
                using (Stream pdfStream = hasPdf
                    ? pdfdocument.InputStream
                    : new FileStream(defaultPdfPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    using (PdfLoadedDocument ldoc = new PdfLoadedDocument(pdfStream))
                    {
                        PdfPageBase page = ldoc.Pages[0];
                        PdfSignature signature = new PdfSignature(ldoc, page, pdfCert, "Signature");
                        signature.Bounds = new RectangleF(new PointF(20, 20), new SizeF(240, 70));
                        ApplySignatureSettings(signature, effectiveReason, effectiveContact, effectiveLocation, Cryptographic, digestAlgorithm, sigAlgorithm, isAuthor, lockSignature);

                        if (System.IO.File.Exists(logoPath))
                        {
                            using (FileStream jpgFile = new FileStream(logoPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                            {
                                PdfBitmap bmp = new PdfBitmap(jpgFile);
                                signature.Appearance.Normal.Graphics.DrawImage(bmp, 0, 0);
                            }
                        }

                        ldoc.Save(outputStream);
                        ldoc.Close(true);
                    }
                }

                outputStream.Position = 0;
                return new FileStreamResult(outputStream, "application/pdf")
                {
                    FileDownloadName = "SignedPDF.pdf"
                };
            }
            catch (Exception ex)
            {
                ViewData["lab"] = "NOTE: Unable to sign the PDF document. " + ex.Message;
                return View();
            }
        }

        private PdfCertificate LoadMldsaCertificate(string sigAlgorithm)
        {
            string certFile;
            string keyFile;
            if (sigAlgorithm == "MLDsa44EcdsaP256Sha256")
            {
                certFile = "MLDsa44EcdsaP256Sha256_cert.pem";
                keyFile = "MLDsa44EcdsaP256Sha256_key.pem";
            }
            else
            {
                certFile = "mldsa65-chain.pem";
                keyFile = "mldsa65-key.pem";
            }

            string certPem = System.IO.File.ReadAllText(ResolveApplicationDataPath(certFile));
            string keyPem = System.IO.File.ReadAllText(ResolveApplicationDataPath(keyFile));
            return PdfCertificate.FromPem(certPem, keyPem);
        }

        private void ApplySignatureSettings(
            PdfSignature signature,
            string reason,
            string contact,
            string location,
            string cryptographic,
            string digestAlgorithm,
            string sigAlgorithm,
            bool isAuthor,
            bool lockSignature)
        {
            signature.Reason = reason;
            signature.ContactInfo = contact;
            signature.LocationInfo = location;

            signature.Certificated = isAuthor;
            if (isAuthor)
            {
                signature.DocumentPermissions = PdfCertificationFlags.ForbidChanges;
            }
            else if (lockSignature)
            {
                signature.IsLocked = true;
            }

            SetCryptographicStandard(cryptographic, signature);
            SetDigestAlgorithm(digestAlgorithm, signature);
            SetSignatureAlgorithm(sigAlgorithm, signature);
        }

        private void SetCryptographicStandard(string cryptographic, PdfSignature signature)
        {
            if (string.Equals(cryptographic, "CAdES", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(cryptographic, "CADES", StringComparison.OrdinalIgnoreCase))
            {
                signature.Settings.CryptographicStandard = CryptographicStandard.CADES;
            }
            else
            {
                signature.Settings.CryptographicStandard = CryptographicStandard.CMS;
            }
        }

        private void SetDigestAlgorithm(string digestAlgorithm, PdfSignature signature)
        {
            switch (digestAlgorithm)
            {
                case "SHA1":
                    signature.Settings.DigestAlgorithm = DigestAlgorithm.SHA1;
                    break;
                case "SHA384":
                    signature.Settings.DigestAlgorithm = DigestAlgorithm.SHA384;
                    break;
                case "SHA512":
                    signature.Settings.DigestAlgorithm = DigestAlgorithm.SHA512;
                    break;
                case "SHA256":
                    signature.Settings.DigestAlgorithm = DigestAlgorithm.SHA256;
                    break;
                case "SHAKE128":
                    signature.Settings.DigestAlgorithm = DigestAlgorithm.SHAKE128;
                    break;
                case "SHAKE256":
                    signature.Settings.DigestAlgorithm = DigestAlgorithm.SHAKE256;
                    break;
                case "RIPEMD160":
                    signature.Settings.DigestAlgorithm = DigestAlgorithm.RIPEMD160;
                    break;
                default:
                    signature.Settings.DigestAlgorithm = DigestAlgorithm.SHA256;
                    break;
            }
        }

        private void SetSignatureAlgorithm(string sigAlgorithm, PdfSignature signature)
        {
            if (string.IsNullOrEmpty(sigAlgorithm))
            {
                signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.Auto;
                return;
            }

            switch (sigAlgorithm)
            {
                case "Rsa":
                    signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.Rsa;
                    break;
                case "Ecdsa":
                    signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.Ecdsa;
                    break;
                case "MLDsa44":
                    signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.MLDsa44;
                    break;
                case "MLDsa65":
                    signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.MLDsa65;
                    break;
                case "MLDsa87":
                    signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.MLDsa87;
                    break;
                case "MLDsa44Ed25519Sha512":
                    signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.MLDsa44Ed25519Sha512;
                    break;
                case "MLDsa44Rsa2048PssSha256":
                    signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.MLDsa44Rsa2048PssSha256;
                    break;
                case "MLDsa44EcdsaP256Sha256":
                    signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.MLDsa44EcdsaP256Sha256;
                    break;
                case "MLDsa65EcdsaP384Sha512":
                    signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.MLDsa65EcdsaP384Sha512;
                    break;
                case "MLDsa65Rsa3072PssSha512":
                    signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.MLDsa65Rsa3072PssSha512;
                    break;
                case "MLDsa87EcdsaP521Sha512":
                    signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.MLDsa87EcdsaP521Sha512;
                    break;
                case "MLDsa87Ed448Shake256":
                    signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.MLDsa87Ed448Shake256;
                    break;
                default:
                    signature.Settings.SignatureAlgorithm = PdfSignatureAlgorithm.Auto;
                    break;
            }
        }
    }
}
