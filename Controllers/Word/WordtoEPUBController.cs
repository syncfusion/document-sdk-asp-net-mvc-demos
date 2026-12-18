#region Copyright
// Copyright Syncfusion Inc. 2001 - 2026. All rights reserved.
// Use of this code is subject to the terms of our license.
// A copy of the current license can be obtained at any time by e-mailing
// licensing@syncfusion.com. Any infringement will be prosecuted under
// applicable laws. 
#endregion

using System;
using System.IO;
using System.Web;
using System.Web.Mvc;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;

namespace EJ2MVCSampleBrowser.Controllers.Word
{
    public partial class WordController : Controller
    {
        #region Word to EPUB
        public ActionResult WordtoEPUB()
        {
            return View();
        }

        [HttpPost]
        public ActionResult WordtoEPUB(HttpPostedFileBase file)
        {
            if (file == null)
            {
                ViewData["Message"] = "Browse a Word document and then click the button to convert as an EPUB document";
                return View();
            }

            var extension = Path.GetExtension(file.FileName).ToLower();
            if (extension != ".doc" && extension != ".docx" && extension != ".dot" && extension != ".dotx" && extension != ".dotm" && extension != ".docm"
                && extension != ".xml" && extension != ".rtf")
            {
                ViewData["Message"] = "Please choose Word format document to convert to EPUB";
                return View();
            }

            try
            {
                //Open the uploaded Word document.
                using (WordDocument document = new WordDocument(file.InputStream, FormatType.Automatic))
                {
                    //Save the document as an EPUB document.
                    MemoryStream outputStream = new MemoryStream();
                    document.Save(outputStream, FormatType.EPub);
                    outputStream.Position = 0;
                    return File(outputStream, "application/epub+zip", Path.GetFileNameWithoutExtension(file.FileName) + ".epub");
                }
            }
            catch (Exception)
            {
                ViewData["Message"] = "Sorry, there was a problem processing your request. Please email support@syncfusion.com for assistance.";
            }
            return View();
        }
        #endregion Word to EPUB
    }
}