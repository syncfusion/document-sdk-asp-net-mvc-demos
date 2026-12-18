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
        #region EPUB to Word
        public ActionResult EPUBtoWord(string button, HttpPostedFileBase file)
        {
            if (button == null)
                return View();
            try
            {
                Stream inputStream;
                string fileName;
                if (file != null)
                {
                    var extension = Path.GetExtension(file.FileName).ToLower();
                    if (extension != ".epub")
                    {
                        ViewData["Message"] = "Please choose EPUB format document to convert to Word";
                        return View();
                    }
                    inputStream = file.InputStream;
                    fileName = Path.GetFileNameWithoutExtension(file.FileName);
                }
                else
                {
                    string filePath = ResolveApplicationDataPath("EPUBToWord.epub", "Data\\Word");
                    inputStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                    fileName = Path.GetFileNameWithoutExtension(filePath);
                }

                using (inputStream)
                //Open the EPUB document.
                using (WordDocument document = new WordDocument(inputStream, FormatType.EPub))
                {
                    //Save the document as a Word (DOCX) document.
                    MemoryStream outputStream = new MemoryStream();
                    document.Save(outputStream, FormatType.Docx);
                    outputStream.Position = 0;
                    return File(outputStream, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", fileName + ".docx");
                }
            }
            catch (Exception)
            {
                ViewData["Message"] = "Sorry, there was a problem processing your request. Please email support@syncfusion.com for assistance.";
            }
            return View();
        }
        #endregion EPUB to Word
    }
}