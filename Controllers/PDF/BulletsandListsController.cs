using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


using Syncfusion.Mvc.Pdf;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Lists;
using System.Drawing;

namespace EJ2MVCSampleBrowser.Controllers.PDF
{
    public partial class PdfController : Controller
    {
        //
        // GET: /BulletsandLists/

        public ActionResult BulletsandLists()
        {
            return View();
        }

        [AcceptVerbs(HttpVerbs.Post)]

        public ActionResult BulletsLists(string InsideBrowser)
        {
            //Create a new PDF document with a 40 pt margin on all sides
            PdfDocument document = new PdfDocument();
            document.PageSettings.Margins.All = 40;
            PdfPage page = document.Pages.Add();
            PdfGraphics g = page.Graphics;
            float w = g.ClientSize.Width;
            float h = g.ClientSize.Height;

            //Fonts
            PdfFont titleFont = new PdfStandardFont(PdfFontFamily.Helvetica, 20, PdfFontStyle.Bold);
            PdfFont subtitleFont = new PdfStandardFont(PdfFontFamily.Helvetica, 10, PdfFontStyle.Regular);
            PdfFont sectionFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12, PdfFontStyle.Bold);
            PdfFont listFont = new PdfStandardFont(PdfFontFamily.Helvetica, 10, PdfFontStyle.Regular);
            PdfFont nestedFont = new PdfStandardFont(PdfFontFamily.Helvetica, 9, PdfFontStyle.Italic);
            PdfFont badgeFont = new PdfStandardFont(PdfFontFamily.Helvetica, 8, PdfFontStyle.Bold);
            PdfFont footerFont = new PdfStandardFont(PdfFontFamily.Helvetica, 8, PdfFontStyle.Italic);

            //Brushes and pens
            PdfBrush white = PdfBrushes.White;
            PdfBrush black = PdfBrushes.Black;
            PdfBrush darkBlue = new PdfSolidBrush(new PdfColor(24, 74, 124));
            PdfBrush teal = new PdfSolidBrush(new PdfColor(0, 121, 107));
            PdfBrush darkGray = new PdfSolidBrush(new PdfColor(55, 55, 55));
            PdfBrush pageBg = new PdfSolidBrush(new PdfColor(248, 251, 250));
            PdfBrush headerBg = new PdfSolidBrush(new PdfColor(19, 78, 94));
            PdfBrush lightTeal = new PdfSolidBrush(new PdfColor(223, 242, 239));
            PdfBrush paleBlue = new PdfSolidBrush(new PdfColor(230, 240, 248));
            PdfBrush footerBg = new PdfSolidBrush(new PdfColor(231, 243, 241));
            PdfBrush decoTeal = new PdfSolidBrush(new PdfColor(26, 148, 132));
            PdfBrush decoBlue = new PdfSolidBrush(new PdfColor(54, 116, 166));
            PdfPen borderPen = new PdfPen(new PdfColor(195, 219, 216), 0.75f);
            PdfPen badgePen = new PdfPen(new PdfColor(0, 121, 107), 0.5f);

            //Background, header and decorative elements (all inside the margins)
            g.DrawRectangle(pageBg, new RectangleF(0, 0, w, h));
            g.Save();
            g.SetClip(new RectangleF(0, 0, w, 100));
            g.DrawRectangle(headerBg, new RectangleF(0, 0, w, 100));
            g.DrawEllipse(decoTeal, new RectangleF(w - 88, -28, 112, 112));
            g.DrawEllipse(decoBlue, new RectangleF(w - 51, 48, 46, 46));
            g.DrawEllipse(lightTeal, new RectangleF(w - 112, 63, 21, 21));
            g.Restore();
            g.DrawRectangle(decoTeal, new RectangleF(0, 100, 8, h - 100));
            g.DrawRectangle(decoTeal, new RectangleF(8, 100, w - 8, 4));

            g.DrawString("SMART TRAVEL PLANNER", titleFont, white, new RectangleF(28, 22, w - 155, 28));
            g.DrawString("Plan with confidence. Pack with purpose. Travel responsibly.", subtitleFont, lightTeal, new RectangleF(29, 58, w - 175, 20));

            PdfStringFormat format = new PdfStringFormat();
            format.LineSpacing = 4;
            float sectionGap = 10;
            float headingHeight = 24;

            Action<string, string, float, PdfBrush> drawHeading = (number, title, y, bg) =>
            {
                DrawRoundedRectangle(g, borderPen, bg, new RectangleF(25, y, w - 50, headingHeight), 5);
                DrawRoundedRectangle(g, badgePen, teal, new RectangleF(30, y + 4, 28, 16), 4);
                g.DrawString(number, badgeFont, white, new RectangleF(37, y + 7, 17, 10));
                g.DrawString(title, sectionFont, darkBlue, new RectangleF(67, y + 5, w - 115, 16));
            };

            float currentY = 120;

            //Section 1: ordered list
            drawHeading("01", "Before You Travel", currentY, paleBlue);
            currentY += headingHeight + 8;
            PdfOrderedList preparation = new PdfOrderedList();
            preparation.Marker.Style = PdfNumberStyle.Numeric;
            preparation.Font = listFont;
            preparation.Marker.Brush = black;
            preparation.StringFormat = format;
            preparation.Indent = 15;
            preparation.TextIndent = 10;
            preparation.Items.Add("Choose the destination and confirm the travel dates.");
            preparation.Items.Add("Prepare a realistic budget for transport, accommodation, food, and activities.");
            preparation.Items.Add("Book transportation and accommodation in advance.");
            preparation.Items.Add("Verify identification documents, permits, and destination requirements.");
            preparation.Items.Add("Create a flexible itinerary and share it with a trusted contact.");
            PdfLayoutResult result = preparation.Draw(page, new RectangleF(42, currentY, w - 72, h - currentY));
            currentY = result.Bounds.Bottom + sectionGap;

            //Section 2: nested unordered lists
            drawHeading("02", "Packing Essentials", currentY, lightTeal);
            currentY += headingHeight + 8;
            PdfUnorderedList packing = new PdfUnorderedList();
            packing.Marker.Style = PdfUnorderedMarkerStyle.Disk;
            packing.Font = listFont;
            packing.Marker.Brush = black;
            packing.StringFormat = format;
            packing.Indent = 15;
            packing.TextIndent = 10;
            packing.Items.Add("Travel documents");
            packing.Items.Add("Clothing and personal items");
            packing.Items.Add("Technology and accessories");

            string[][] packingItems =
            {
                new[] { "Passport, identification card, and required permits", "Transportation and accommodation confirmations", "Emergency contacts and travel insurance details" },
                new[] { "Weather-appropriate and comfortable clothing", "Reusable water bottle and personal care essentials", "Compact first-aid supplies and required medication" },
                new[] { "Mobile phone, charger, and portable power bank", "Universal travel adapter and charging cables", "Offline maps, digital tickets, and document backups" }
            };
            for (int i = 0; i < packingItems.Length; i++)
            {
                PdfUnorderedList sub = new PdfUnorderedList();
                sub.Marker.Style = PdfUnorderedMarkerStyle.Circle;
                sub.Font = nestedFont;
                sub.Marker.Brush = darkGray;
                sub.StringFormat = format;
                sub.Indent = 22;
                sub.TextIndent = 10;
                foreach (string item in packingItems[i])
                    sub.Items.Add(item);
                packing.Items[i].SubList = sub;
            }
            result = packing.Draw(page, new RectangleF(42, currentY, w - 72, h - currentY));
            currentY = result.Bounds.Bottom + sectionGap;

            //Section 3: icon-based bullets (custom marker drawn with graphics)
            drawHeading("03", "Travel Responsibly", currentY, paleBlue);
            currentY += headingHeight + 8;
            string[] responsible =
            {
                "Support local businesses, guides, markets, and community-based experiences.",
                "Carry reusable essentials and avoid unnecessary single-use items.",
                "Respect local customs, public spaces, wildlife, and natural environments.",
                "Use public transportation, shared mobility, or walking whenever practical."
            };
            using (System.IO.FileStream imageStream = new System.IO.FileStream(ResolveApplicationImagePath("travel-marker.png"), System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.ReadWrite))
            {
                PdfImage markerImage = PdfImage.FromStream(imageStream);
                foreach (string item in responsible)
                {
                    g.DrawImage(markerImage, new RectangleF(46, currentY, 16, 16));
                    g.DrawString(item, listFont, black, new RectangleF(70, currentY, w - 70 - 24, 25));
                    currentY += 25;
                }
            }

            //Footer
            g.DrawRectangle(footerBg, new RectangleF(8, h - 42, w - 8, 42));
            g.DrawRectangle(decoTeal, new RectangleF(8, h - 42, w - 8, 1));
            g.DrawString("Good planning creates more time for meaningful experiences.", footerFont, darkBlue, new RectangleF(28, h - 27, w - 90, 15));

            //Stream the output to the browser.    
            if (InsideBrowser == "Browser")
                return document.ExportAsActionResult("sample.pdf", HttpContext.ApplicationInstance.Response, HttpReadType.Open);
            else
                return document.ExportAsActionResult("sample.pdf", HttpContext.ApplicationInstance.Response, HttpReadType.Save);
        }

        private static void DrawRoundedRectangle(PdfGraphics graphics, PdfPen pen, PdfBrush brush, RectangleF bounds, float radius)
        {
            float d = radius * 2;
            PdfPath path = new PdfPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            graphics.DrawPath(pen, brush, path);
        }

    }
}
