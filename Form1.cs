using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.draw;
using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
      

        private void chkOnions_CheckedChanged(object sender, EventArgs e)
        {
            grpToppings_Price();
        }

        private void btnPdf_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PDF Files (*.pdf)|*.pdf";
            sfd.FileName = "PizzaInvoice.pdf";

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            Document doc = new Document(PageSize.A4, 40, 40, 40, 40);
            PdfWriter.GetInstance(doc, new FileStream(sfd.FileName, FileMode.Create));
            doc.Open();

            // ---------- Fonts ----------
            Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
            Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
            Font normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 11);

            // ---------- Title ----------
            Paragraph title = new Paragraph("Pizza Order Invoice", titleFont);
            title.Alignment = Element.ALIGN_CENTER;
            doc.Add(title);
            doc.Add(new Paragraph("\n"));

            // ---------- Line ----------
            LineSeparator line = new LineSeparator();
            doc.Add(new Chunk(line));
            doc.Add(new Paragraph("\n"));

            // ---------- Table ----------
            PdfPTable table = new PdfPTable(2);
            table.WidthPercentage = 100;
            table.SetWidths(new float[] { 30f, 70f });

            PdfPCell h1 = new PdfPCell(new Phrase("Item", headerFont));
            PdfPCell h2 = new PdfPCell(new Phrase("Details", headerFont));
            h1.HorizontalAlignment = Element.ALIGN_CENTER;
            h2.HorizontalAlignment = Element.ALIGN_CENTER;
            h1.BackgroundColor = BaseColor.LIGHT_GRAY;
            h2.BackgroundColor = BaseColor.LIGHT_GRAY;

            table.AddCell(h1);
            table.AddCell(h2);

            // ---------- Size ----------
            string size =
                radSamll.Checked ? "Small"   :
                radMeduim.Checked ? "Medium" :
                radLarge.Checked ? "Large" : "Not Selected";
            

            table.AddCell(new Phrase("Size", normalFont));
            table.AddCell(new Phrase(size, normalFont));

            // ---------- Crust ----------
            string crust =
                radThin.Checked ? "Thin" :
                radThick.Checked ? "Thick" : "Not Selected";

            table.AddCell(new Phrase("Crust", normalFont));
            table.AddCell(new Phrase(crust, normalFont));

            // ---------- Where To Eat ----------
            string eat =
                radInside.Checked ? "Inside" :
                radTakeAway.Checked ? "Take Away" : "Not Selected";

            table.AddCell(new Phrase("Where To Eat", normalFont));
            table.AddCell(new Phrase(eat, normalFont));

            // ---------- Toppings ----------
            string toppings = "";

            if (chkExtraaCheese.Checked) toppings += "Extra Cheese, ";
            if (chkOnions.Checked) toppings += "Onions, ";
            if (chkOlives.Checked) toppings += "Olives, ";
            if (chkGreenPappers.Checked) toppings += "Green Peppers, ";
            if (chkMushroom.Checked) toppings += "Mushroom, ";
            if (chktomatos.Checked) toppings += "Tomatoes, ";

            toppings = string.IsNullOrEmpty(toppings)
                ? "No Toppings"
                : toppings.TrimEnd(',', ' ');

            table.AddCell(new Phrase("Toppings", normalFont));
            table.AddCell(new Phrase(toppings, normalFont));

            // ---------- Add Table ----------
            doc.Add(table);

            // ---------- Footer ----------
            doc.Add(new Paragraph("\n"));
            Paragraph footer = new Paragraph("Thank you for your order ❤️", headerFont);
            footer.Alignment = Element.ALIGN_CENTER;
            doc.Add(footer);

            doc.Close();

            MessageBox.Show("Invoice PDF Created Successfully ✅");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            string tempPath = Path.Combine(
        Path.GetTempPath(),
        "PizzaPreview.pdf"
    );

            Document doc = new Document(PageSize.A4, 40, 40, 40, 40);
            PdfWriter.GetInstance(doc, new FileStream(tempPath, FileMode.Create));
            doc.Open();

            Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
            Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
            Font normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 11);

            Paragraph title = new Paragraph("Pizza Order Invoice", titleFont);
            title.Alignment = Element.ALIGN_CENTER;
            doc.Add(title);
            doc.Add(new Paragraph("\n"));

            LineSeparator line = new LineSeparator();
            doc.Add(new Chunk(line));
            doc.Add(new Paragraph("\n"));

            PdfPTable table = new PdfPTable(2);
            table.WidthPercentage = 100;
            table.SetWidths(new float[] { 30f, 70f });

            PdfPCell h1 = new PdfPCell(new Phrase("Item", headerFont));
            PdfPCell h2 = new PdfPCell(new Phrase("Details", headerFont));
            h1.HorizontalAlignment = Element.ALIGN_CENTER;
            h2.HorizontalAlignment = Element.ALIGN_CENTER;
            h1.BackgroundColor = BaseColor.LIGHT_GRAY;
            h2.BackgroundColor = BaseColor.LIGHT_GRAY;

            table.AddCell(h1);
            table.AddCell(h2);

            string size =
                radSamll.Checked ? "Small" :
                radMeduim.Checked ? "Medium" :
                radLarge.Checked ? "Large" : "Not Selected";

            table.AddCell("Size");
            table.AddCell(size);

            string crust =
               radThin .Checked ? "Thin" :
                radThick.Checked ? "Thick" : "Not Selected";

            table.AddCell("Crust");
            table.AddCell(crust);

            string eat =
                radInside.Checked ? "Inside" :
                radTakeAway.Checked ? "Take Away" : "Not Selected";

            table.AddCell("Where To Eat");
            table.AddCell(eat);

            string toppings = "";
            if (chkExtraaCheese.Checked) toppings += "Extra Cheese, ";
            if (chkOnions.Checked) toppings += "Onions, ";
            if (chkOlives.Checked) toppings += "Olives, ";
            if (chkGreenPappers.Checked) toppings += "Green Peppers, ";
            if (chkMushroom.Checked) toppings += "Mushroom, ";
            if (chktomatos.Checked) toppings += "Tomatoes, ";

            toppings = toppings == "" ? "No Toppings" : toppings.TrimEnd(',', ' ');

            table.AddCell("Toppings");
            table.AddCell(toppings);

            doc.Add(table);

            doc.Add(new Paragraph("\n"));
            Paragraph footer = new Paragraph("Thank you for your order ❤️", headerFont);
            footer.Alignment = Element.ALIGN_CENTER;
            doc.Add(footer);

            doc.Close();


            // -------- Preview inside form --------
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = tempPath,
                UseShellExecute = true
            });
        }

        private void UpdatePrice() {


            txtTotalPrice.Text =( grpSize_Price() + grpToppings_Price() + grpCrust_Price() + grpWhereToEat_Price()).ToString();




        }
     
        private int grpSize_Price()
        {
            int Price = 0;
            if (radSamll.Checked)
                Price += Convert.ToInt32(radSamll.Tag);

            if (radMeduim.Checked)
                Price += Convert.ToInt32(radMeduim.Tag);

            if (radLarge.Checked)
                Price += Convert.ToInt32(radLarge.Tag);

            txtSize.Text =Price.ToString();
            return Price;
        }
        private int grpToppings_Price()
        {
            int Price = 0;
            if (chkExtraaCheese.Checked)
                Price += Convert.ToInt32(chkExtraaCheese.Tag);
            if (chkGreenPappers.Checked)
                Price += Convert.ToInt32(chkGreenPappers.Tag);
            if (chkMushroom.Checked)
                Price += Convert.ToInt32(chkMushroom.Tag);
            if (chkOnions.Checked)
                Price += Convert.ToInt32(chkOnions.Tag);
            if (chkOlives.Checked)
                Price += Convert.ToInt32(chkOlives.Tag);
            if (chktomatos.Checked)
                Price += Convert.ToInt32(chktomatos.Tag);
            txtToppings.Text = Price.ToString();

            return Price; 
        }
        private int grpCrust_Price()
        {
            int Price = 0;
            if (radThin.Checked)
                Price += Convert.ToInt32(radThin.Tag);

            if (radThick.Checked)
                Price += Convert.ToInt32(radThick.Tag);

            txtCrust.Text = Price.ToString();

            return Price;
        }
        private int grpWhereToEat_Price()
        {
            int Price = 0;
            if (radInside.Checked)
                Price += Convert.ToInt32(radInside.Tag);

            if (radTakeAway.Checked)
                Price += Convert.ToInt32(radTakeAway.Tag);

            txtWhereToEat.Text = Price.ToString();

          return Price ;
        }
        private void radSamll_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();
        }
       
        private void grpSize_Enter(object sender, EventArgs e)
        {

        }

        private void radMeduim_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();
        }

        private void radLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();
        }

        private void radThin_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();
        }

        private void radThick_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();
        }

        private void grpCurst_Enter(object sender, EventArgs e)
        {

        }

        private void txtSize_Click(object sender, EventArgs e)
        {

        }

        private void txtWhereToEat_Click(object sender, EventArgs e)
        {

        }

        private void txtTotalPrice_Click(object sender, EventArgs e)
        {

        }

        private void txtToppings_Click(object sender, EventArgs e)
        {

        }

        private void txtCrust_Click(object sender, EventArgs e)
        {

        }

        private void lbSize_Click(object sender, EventArgs e)
        {

        }

        private void chkExtraaCheese_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();
        }

        private void grpTopppings_Enter(object sender, EventArgs e)
        {

        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();
        }

        private void chkGreenPappers_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();
        }

        private void chkMushroom_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();
        }

        private void chktomatos_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();
        }

        private void radInside_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();
        }

        private void radTakeAway_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            radSamll.Checked = true;
            radThin.Checked = true;
            radTakeAway.Checked = true;
            chkExtraaCheese.Checked = false;
            chkGreenPappers.Checked = false;
            chkMushroom.Checked = false;
            chkOlives.Checked = false;
            chkOnions.Checked = false;
            chktomatos.Checked = false;

            txtCrust.Text = "";
            txtSize.Text = "";
            txtToppings.Text = "";
            txtWhereToEat.Text = "";
            txtTotalPrice.Text = "";

        }
    }
}
