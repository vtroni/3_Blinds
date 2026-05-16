namespace _3_Blinds
{
    partial class frmBlinds
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        private void InitializeComponent()
        {
            labelWidth = new Label();
            labelWidthUnit = new Label();
            textBoxWidth = new TextBox();
            labelHeight = new Label();
            labelHeightUnit = new Label();
            textBoxHeight = new TextBox();
            panel1 = new Panel();
            radButtonAluminum = new RadioButton();
            radButtonPlastic = new RadioButton();
            labelCost = new Label();
            labelCostValue = new Label();
            buttonCalc = new Button();
            buttonExit = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // labelWidth
            // 
            labelWidth.AutoSize = true;
            labelWidth.Location = new Point(20, 25);
            labelWidth.Name = "labelWidth";
            labelWidth.Size = new Size(55, 15);
            labelWidth.TabIndex = 0;
            labelWidth.Text = "Ширина:";
            // 
            // labelWidthUnit
            // 
            labelWidthUnit.AutoSize = true;
            labelWidthUnit.Location = new Point(238, 25);
            labelWidthUnit.Name = "labelWidthUnit";
            labelWidthUnit.Size = new Size(22, 15);
            labelWidthUnit.TabIndex = 2;
            labelWidthUnit.Text = "см";
            // 
            // textBoxWidth
            // 
            textBoxWidth.Location = new Point(100, 22);
            textBoxWidth.Name = "textBoxWidth";
            textBoxWidth.Size = new Size(130, 23);
            textBoxWidth.TabIndex = 1;
            // 
            // labelHeight
            // 
            labelHeight.AutoSize = true;
            labelHeight.Location = new Point(20, 58);
            labelHeight.Name = "labelHeight";
            labelHeight.Size = new Size(50, 15);
            labelHeight.TabIndex = 3;
            labelHeight.Text = "Висота:";
            // 
            // labelHeightUnit
            // 
            labelHeightUnit.AutoSize = true;
            labelHeightUnit.Location = new Point(238, 58);
            labelHeightUnit.Name = "labelHeightUnit";
            labelHeightUnit.Size = new Size(22, 15);
            labelHeightUnit.TabIndex = 5;
            labelHeightUnit.Text = "см";
            // 
            // textBoxHeight
            // 
            textBoxHeight.Location = new Point(100, 55);
            textBoxHeight.Name = "textBoxHeight";
            textBoxHeight.Size = new Size(130, 23);
            textBoxHeight.TabIndex = 4;
            // 
            // panel1
            // 
            panel1.Controls.Add(radButtonAluminum);
            panel1.Controls.Add(radButtonPlastic);
            panel1.Location = new Point(18, 95);
            panel1.Name = "panel1";
            panel1.Size = new Size(270, 35);
            panel1.TabIndex = 6;
            // 
            // radButtonAluminum
            // 
            radButtonAluminum.AutoSize = true;
            radButtonAluminum.Checked = true;
            radButtonAluminum.Location = new Point(5, 8);
            radButtonAluminum.Name = "radButtonAluminum";
            radButtonAluminum.Size = new Size(85, 19);
            radButtonAluminum.TabIndex = 0;
            radButtonAluminum.TabStop = true;
            radButtonAluminum.Text = "алюміній";
            radButtonAluminum.UseVisualStyleBackColor = true;
            // 
            // radButtonPlastic
            // 
            radButtonPlastic.AutoSize = true;
            radButtonPlastic.Location = new Point(163, 8);
            radButtonPlastic.Name = "radButtonPlastic";
            radButtonPlastic.Size = new Size(69, 19);
            radButtonPlastic.TabIndex = 1;
            radButtonPlastic.Text = "пластик";
            radButtonPlastic.UseVisualStyleBackColor = true;
            // 
            // labelCost
            // 
            labelCost.AutoSize = true;
            labelCost.Location = new Point(18, 155);
            labelCost.Name = "labelCost";
            labelCost.Size = new Size(70, 15);
            labelCost.TabIndex = 7;
            labelCost.Text = "Вартість:";
            // 
            // labelCostValue
            // 
            labelCostValue.Location = new Point(120, 155);
            labelCostValue.Name = "labelCostValue";
            labelCostValue.Size = new Size(155, 23);
            labelCostValue.TabIndex = 8;
            labelCostValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // buttonCalc
            // 
            buttonCalc.Location = new Point(20, 195);
            buttonCalc.Name = "buttonCalc";
            buttonCalc.Size = new Size(110, 35);
            buttonCalc.TabIndex = 9;
            buttonCalc.Text = "Розрахувати";
            buttonCalc.UseVisualStyleBackColor = true;
            buttonCalc.Click += buttonCalc_Click;
            // 
            // buttonExit
            // 
            buttonExit.Location = new Point(165, 195);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(110, 35);
            buttonExit.TabIndex = 10;
            buttonExit.Text = "Вихід";
            buttonExit.UseVisualStyleBackColor = true;
            buttonExit.Click += buttonExit_Click;
            // 
            // frmBlinds
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(300, 248);
            Controls.Add(labelWidth);
            Controls.Add(textBoxWidth);
            Controls.Add(labelWidthUnit);
            Controls.Add(labelHeight);
            Controls.Add(textBoxHeight);
            Controls.Add(labelHeightUnit);
            Controls.Add(panel1);
            Controls.Add(labelCost);
            Controls.Add(labelCostValue);
            Controls.Add(buttonCalc);
            Controls.Add(buttonExit);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmBlinds";
            Text = "Жалюзі";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelWidth;
        private System.Windows.Forms.Label labelWidthUnit;
        private System.Windows.Forms.TextBox textBoxWidth;
        private System.Windows.Forms.Label labelHeight;
        private System.Windows.Forms.Label labelHeightUnit;
        private System.Windows.Forms.TextBox textBoxHeight;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton radButtonAluminum;
        private System.Windows.Forms.RadioButton radButtonPlastic;
        private System.Windows.Forms.Label labelCost;
        private System.Windows.Forms.Label labelCostValue;
        private System.Windows.Forms.Button buttonCalc;
        private System.Windows.Forms.Button buttonExit;
    }
}
