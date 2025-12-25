namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.grpSize = new System.Windows.Forms.GroupBox();
            this.radLarge = new System.Windows.Forms.RadioButton();
            this.radMeduim = new System.Windows.Forms.RadioButton();
            this.radSamll = new System.Windows.Forms.RadioButton();
            this.grpCurst = new System.Windows.Forms.GroupBox();
            this.radThick = new System.Windows.Forms.RadioButton();
            this.radThin = new System.Windows.Forms.RadioButton();
            this.grpTopppings = new System.Windows.Forms.GroupBox();
            this.chktomatos = new System.Windows.Forms.CheckBox();
            this.chkOlives = new System.Windows.Forms.CheckBox();
            this.chkGreenPappers = new System.Windows.Forms.CheckBox();
            this.chkMushroom = new System.Windows.Forms.CheckBox();
            this.chkExtraaCheese = new System.Windows.Forms.CheckBox();
            this.chkOnions = new System.Windows.Forms.CheckBox();
            this.grpEat = new System.Windows.Forms.GroupBox();
            this.radTakeAway = new System.Windows.Forms.RadioButton();
            this.radInside = new System.Windows.Forms.RadioButton();
            this.btnPdf = new System.Windows.Forms.Button();
            this.btnPreview = new System.Windows.Forms.Button();
            this.lbSize = new System.Windows.Forms.Label();
            this.txtSize = new System.Windows.Forms.Label();
            this.txtToppings = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtCrust = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtWhereToEat = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTotalPrice = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label2 = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.grpSize.SuspendLayout();
            this.grpCurst.SuspendLayout();
            this.grpTopppings.SuspendLayout();
            this.grpEat.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpSize
            // 
            this.grpSize.Controls.Add(this.radLarge);
            this.grpSize.Controls.Add(this.radMeduim);
            this.grpSize.Controls.Add(this.radSamll);
            resources.ApplyResources(this.grpSize, "grpSize");
            this.grpSize.ForeColor = System.Drawing.Color.Red;
            this.grpSize.Name = "grpSize";
            this.grpSize.TabStop = false;
            this.grpSize.Enter += new System.EventHandler(this.grpSize_Enter);
            // 
            // radLarge
            // 
            resources.ApplyResources(this.radLarge, "radLarge");
            this.radLarge.ForeColor = System.Drawing.Color.Black;
            this.radLarge.Name = "radLarge";
            this.radLarge.TabStop = true;
            this.radLarge.Tag = "15";
            this.radLarge.UseVisualStyleBackColor = true;
            this.radLarge.CheckedChanged += new System.EventHandler(this.radLarge_CheckedChanged);
            // 
            // radMeduim
            // 
            resources.ApplyResources(this.radMeduim, "radMeduim");
            this.radMeduim.ForeColor = System.Drawing.Color.Black;
            this.radMeduim.Name = "radMeduim";
            this.radMeduim.TabStop = true;
            this.radMeduim.Tag = "10";
            this.radMeduim.UseVisualStyleBackColor = true;
            this.radMeduim.CheckedChanged += new System.EventHandler(this.radMeduim_CheckedChanged);
            // 
            // radSamll
            // 
            resources.ApplyResources(this.radSamll, "radSamll");
            this.radSamll.Cursor = System.Windows.Forms.Cursors.AppStarting;
            this.radSamll.ForeColor = System.Drawing.Color.Black;
            this.radSamll.Name = "radSamll";
            this.radSamll.TabStop = true;
            this.radSamll.Tag = "5";
            this.radSamll.UseVisualStyleBackColor = true;
            this.radSamll.CheckedChanged += new System.EventHandler(this.radSamll_CheckedChanged);
            // 
            // grpCurst
            // 
            this.grpCurst.Controls.Add(this.radThick);
            this.grpCurst.Controls.Add(this.radThin);
            resources.ApplyResources(this.grpCurst, "grpCurst");
            this.grpCurst.Name = "grpCurst";
            this.grpCurst.TabStop = false;
            this.grpCurst.Enter += new System.EventHandler(this.grpCurst_Enter);
            // 
            // radThick
            // 
            resources.ApplyResources(this.radThick, "radThick");
            this.radThick.ForeColor = System.Drawing.Color.Black;
            this.radThick.Name = "radThick";
            this.radThick.TabStop = true;
            this.radThick.Tag = "5";
            this.radThick.UseVisualStyleBackColor = true;
            this.radThick.CheckedChanged += new System.EventHandler(this.radThick_CheckedChanged);
            // 
            // radThin
            // 
            resources.ApplyResources(this.radThin, "radThin");
            this.radThin.ForeColor = System.Drawing.Color.Black;
            this.radThin.Name = "radThin";
            this.radThin.TabStop = true;
            this.radThin.Tag = "1";
            this.radThin.UseVisualStyleBackColor = true;
            this.radThin.CheckedChanged += new System.EventHandler(this.radThin_CheckedChanged);
            // 
            // grpTopppings
            // 
            this.grpTopppings.Controls.Add(this.chktomatos);
            this.grpTopppings.Controls.Add(this.chkOlives);
            this.grpTopppings.Controls.Add(this.chkGreenPappers);
            this.grpTopppings.Controls.Add(this.chkMushroom);
            this.grpTopppings.Controls.Add(this.chkExtraaCheese);
            this.grpTopppings.Controls.Add(this.chkOnions);
            resources.ApplyResources(this.grpTopppings, "grpTopppings");
            this.grpTopppings.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.grpTopppings.Name = "grpTopppings";
            this.grpTopppings.TabStop = false;
            this.grpTopppings.Enter += new System.EventHandler(this.grpTopppings_Enter);
            // 
            // chktomatos
            // 
            resources.ApplyResources(this.chktomatos, "chktomatos");
            this.chktomatos.BackColor = System.Drawing.Color.Transparent;
            this.chktomatos.Name = "chktomatos";
            this.chktomatos.Tag = "1";
            this.chktomatos.UseVisualStyleBackColor = false;
            this.chktomatos.CheckedChanged += new System.EventHandler(this.chktomatos_CheckedChanged);
            // 
            // chkOlives
            // 
            resources.ApplyResources(this.chkOlives, "chkOlives");
            this.chkOlives.Name = "chkOlives";
            this.chkOlives.Tag = "1";
            this.chkOlives.UseVisualStyleBackColor = true;
            this.chkOlives.CheckedChanged += new System.EventHandler(this.chkOlives_CheckedChanged);
            // 
            // chkGreenPappers
            // 
            resources.ApplyResources(this.chkGreenPappers, "chkGreenPappers");
            this.chkGreenPappers.Name = "chkGreenPappers";
            this.chkGreenPappers.TabStop = false;
            this.chkGreenPappers.Tag = "1";
            this.chkGreenPappers.UseVisualStyleBackColor = true;
            this.chkGreenPappers.CheckedChanged += new System.EventHandler(this.chkGreenPappers_CheckedChanged);
            // 
            // chkMushroom
            // 
            resources.ApplyResources(this.chkMushroom, "chkMushroom");
            this.chkMushroom.Name = "chkMushroom";
            this.chkMushroom.Tag = "1";
            this.chkMushroom.UseVisualStyleBackColor = true;
            this.chkMushroom.CheckedChanged += new System.EventHandler(this.chkMushroom_CheckedChanged);
            // 
            // chkExtraaCheese
            // 
            resources.ApplyResources(this.chkExtraaCheese, "chkExtraaCheese");
            this.chkExtraaCheese.Name = "chkExtraaCheese";
            this.chkExtraaCheese.TabStop = false;
            this.chkExtraaCheese.Tag = "1";
            this.chkExtraaCheese.UseVisualStyleBackColor = true;
            this.chkExtraaCheese.CheckedChanged += new System.EventHandler(this.chkExtraaCheese_CheckedChanged);
            // 
            // chkOnions
            // 
            resources.ApplyResources(this.chkOnions, "chkOnions");
            this.chkOnions.Name = "chkOnions";
            this.chkOnions.Tag = "1";
            this.chkOnions.UseVisualStyleBackColor = true;
            this.chkOnions.CheckedChanged += new System.EventHandler(this.chkOnions_CheckedChanged);
            // 
            // grpEat
            // 
            this.grpEat.Controls.Add(this.radTakeAway);
            this.grpEat.Controls.Add(this.radInside);
            resources.ApplyResources(this.grpEat, "grpEat");
            this.grpEat.Name = "grpEat";
            this.grpEat.TabStop = false;
            // 
            // radTakeAway
            // 
            resources.ApplyResources(this.radTakeAway, "radTakeAway");
            this.radTakeAway.ForeColor = System.Drawing.Color.Black;
            this.radTakeAway.Name = "radTakeAway";
            this.radTakeAway.TabStop = true;
            this.radTakeAway.Tag = "5";
            this.radTakeAway.UseVisualStyleBackColor = true;
            this.radTakeAway.CheckedChanged += new System.EventHandler(this.radTakeAway_CheckedChanged);
            // 
            // radInside
            // 
            resources.ApplyResources(this.radInside, "radInside");
            this.radInside.ForeColor = System.Drawing.Color.Black;
            this.radInside.Name = "radInside";
            this.radInside.TabStop = true;
            this.radInside.Tag = "1";
            this.radInside.UseVisualStyleBackColor = true;
            this.radInside.CheckedChanged += new System.EventHandler(this.radInside_CheckedChanged);
            // 
            // btnPdf
            // 
            this.btnPdf.BackColor = System.Drawing.Color.Transparent;
            this.btnPdf.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            resources.ApplyResources(this.btnPdf, "btnPdf");
            this.btnPdf.Name = "btnPdf";
            this.btnPdf.UseVisualStyleBackColor = false;
            this.btnPdf.Click += new System.EventHandler(this.btnPdf_Click);
            // 
            // btnPreview
            // 
            this.btnPreview.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            resources.ApplyResources(this.btnPreview, "btnPreview");
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.UseVisualStyleBackColor = true;
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
            // 
            // lbSize
            // 
            resources.ApplyResources(this.lbSize, "lbSize");
            this.lbSize.Name = "lbSize";
            this.lbSize.Click += new System.EventHandler(this.lbSize_Click);
            // 
            // txtSize
            // 
            this.txtSize.BackColor = System.Drawing.SystemColors.ButtonFace;
            resources.ApplyResources(this.txtSize, "txtSize");
            this.txtSize.ForeColor = System.Drawing.Color.Black;
            this.txtSize.Name = "txtSize";
            this.txtSize.Click += new System.EventHandler(this.txtSize_Click);
            // 
            // txtToppings
            // 
            resources.ApplyResources(this.txtToppings, "txtToppings");
            this.txtToppings.ForeColor = System.Drawing.Color.Black;
            this.txtToppings.Name = "txtToppings";
            this.txtToppings.Click += new System.EventHandler(this.txtToppings_Click);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // txtCrust
            // 
            resources.ApplyResources(this.txtCrust, "txtCrust");
            this.txtCrust.ForeColor = System.Drawing.Color.Black;
            this.txtCrust.Name = "txtCrust";
            this.txtCrust.Click += new System.EventHandler(this.txtCrust_Click);
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // txtWhereToEat
            // 
            resources.ApplyResources(this.txtWhereToEat, "txtWhereToEat");
            this.txtWhereToEat.ForeColor = System.Drawing.Color.Black;
            this.txtWhereToEat.Name = "txtWhereToEat";
            this.txtWhereToEat.Click += new System.EventHandler(this.txtWhereToEat_Click);
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // txtTotalPrice
            // 
            resources.ApplyResources(this.txtTotalPrice, "txtTotalPrice");
            this.txtTotalPrice.ForeColor = System.Drawing.Color.Black;
            this.txtTotalPrice.Name = "txtTotalPrice";
            this.txtTotalPrice.Click += new System.EventHandler(this.txtTotalPrice_Click);
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
            this.tableLayoutPanel1.Controls.Add(this.txtSize, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label3, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtWhereToEat, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtToppings, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label7, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtCrust, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.lbSize, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label5, 2, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            // 
            // btnClear
            // 
            resources.ApplyResources(this.btnClear, "btnClear");
            this.btnClear.Name = "btnClear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // Form1
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.txtTotalPrice);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnPreview);
            this.Controls.Add(this.btnPdf);
            this.Controls.Add(this.grpEat);
            this.Controls.Add(this.grpTopppings);
            this.Controls.Add(this.grpCurst);
            this.Controls.Add(this.grpSize);
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpSize.ResumeLayout(false);
            this.grpSize.PerformLayout();
            this.grpCurst.ResumeLayout(false);
            this.grpCurst.PerformLayout();
            this.grpTopppings.ResumeLayout(false);
            this.grpTopppings.PerformLayout();
            this.grpEat.ResumeLayout(false);
            this.grpEat.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpSize;
        private System.Windows.Forms.RadioButton radLarge;
        private System.Windows.Forms.RadioButton radMeduim;
        private System.Windows.Forms.RadioButton radSamll;
        private System.Windows.Forms.GroupBox grpCurst;
        private System.Windows.Forms.RadioButton radThick;
        private System.Windows.Forms.RadioButton radThin;
        private System.Windows.Forms.GroupBox grpTopppings;
        private System.Windows.Forms.CheckBox chkExtraaCheese;
        private System.Windows.Forms.CheckBox chkOnions;
        private System.Windows.Forms.CheckBox chkOlives;
        private System.Windows.Forms.CheckBox chktomatos;
        private System.Windows.Forms.CheckBox chkGreenPappers;
        private System.Windows.Forms.CheckBox chkMushroom;
        private System.Windows.Forms.GroupBox grpEat;
        private System.Windows.Forms.RadioButton radTakeAway;
        private System.Windows.Forms.RadioButton radInside;
        private System.Windows.Forms.Button btnPdf;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.Label lbSize;
        private System.Windows.Forms.Label txtSize;
        private System.Windows.Forms.Label txtToppings;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label txtCrust;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label txtWhereToEat;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label txtTotalPrice;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnClear;
    }
}

