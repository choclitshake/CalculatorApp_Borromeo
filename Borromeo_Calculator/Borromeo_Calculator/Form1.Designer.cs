namespace Borromeo_Calculator
{
    partial class Calculator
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

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblSummary = new Label();
            tfDisplay = new TextBox();
            btnDot = new Button();
            btnZero = new Button();
            btnEquals = new Button();
            btnDiv = new Button();
            btnFour = new Button();
            btnFive = new Button();
            btnSix = new Button();
            btnMinus = new Button();
            btnSeven = new Button();
            btnEight = new Button();
            btnNine = new Button();
            btnPlus = new Button();
            btnClear = new Button();
            btnBackspace = new Button();
            btnMult = new Button();
            btnThree = new Button();
            btnTwo = new Button();
            btnOne = new Button();
            SuspendLayout();
            // 
            // lblSummary
            // 
            lblSummary.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("Staatliches", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSummary.ForeColor = Color.White;
            lblSummary.Location = new Point(27, 25);
            lblSummary.MaximumSize = new Size(460, 25);
            lblSummary.MinimumSize = new Size(460, 0);
            lblSummary.Name = "lblSummary";
            lblSummary.RightToLeft = RightToLeft.No;
            lblSummary.Size = new Size(460, 25);
            lblSummary.TabIndex = 0;
            lblSummary.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tfDisplay
            // 
            tfDisplay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tfDisplay.BackColor = Color.Lavender;
            tfDisplay.BorderStyle = BorderStyle.None;
            tfDisplay.Cursor = Cursors.IBeam;
            tfDisplay.Font = new Font("Staatliches", 32.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tfDisplay.ForeColor = Color.DarkSlateBlue;
            tfDisplay.Location = new Point(32, 62);
            tfDisplay.MaximumSize = new Size(460, 60);
            tfDisplay.Name = "tfDisplay";
            tfDisplay.PlaceholderText = "0";
            tfDisplay.ReadOnly = true;
            tfDisplay.Size = new Size(460, 54);
            tfDisplay.TabIndex = 0;
            tfDisplay.TextAlign = HorizontalAlignment.Right;
            // 
            // btnDot
            // 
            btnDot.BackColor = SystemColors.Control;
            btnDot.FlatAppearance.BorderSize = 0;
            btnDot.Font = new Font("Staatliches", 18F);
            btnDot.Location = new Point(33, 558);
            btnDot.Name = "btnDot";
            btnDot.Size = new Size(100, 100);
            btnDot.TabIndex = 17;
            btnDot.Text = ".";
            btnDot.UseVisualStyleBackColor = false;
            btnDot.Click += btnDot_Click;
            // 
            // btnZero
            // 
            btnZero.BackColor = SystemColors.Control;
            btnZero.FlatAppearance.BorderSize = 0;
            btnZero.Font = new Font("Staatliches", 18F);
            btnZero.Location = new Point(151, 558);
            btnZero.Name = "btnZero";
            btnZero.Size = new Size(100, 100);
            btnZero.TabIndex = 1;
            btnZero.Text = "0";
            btnZero.UseVisualStyleBackColor = false;
            btnZero.Click += DigitButtonClick;
            // 
            // btnEquals
            // 
            btnEquals.BackColor = Color.DarkOrange;
            btnEquals.FlatAppearance.BorderSize = 0;
            btnEquals.FlatStyle = FlatStyle.Flat;
            btnEquals.Font = new Font("Staatliches", 18F);
            btnEquals.ForeColor = SystemColors.ControlLightLight;
            btnEquals.Location = new Point(270, 558);
            btnEquals.Name = "btnEquals";
            btnEquals.Size = new Size(100, 100);
            btnEquals.TabIndex = 18;
            btnEquals.Text = "=";
            btnEquals.UseVisualStyleBackColor = false;
            btnEquals.Click += btnEquals_Click;
            // 
            // btnDiv
            // 
            btnDiv.BackColor = Color.LightSteelBlue;
            btnDiv.FlatAppearance.BorderSize = 0;
            btnDiv.FlatStyle = FlatStyle.Flat;
            btnDiv.Font = new Font("Staatliches", 18F);
            btnDiv.Location = new Point(391, 558);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(100, 100);
            btnDiv.TabIndex = 16;
            btnDiv.Text = "/";
            btnDiv.UseVisualStyleBackColor = false;
            btnDiv.Click += OperatorButtonClick;
            // 
            // btnFour
            // 
            btnFour.BackColor = SystemColors.Control;
            btnFour.FlatAppearance.BorderSize = 0;
            btnFour.Font = new Font("Staatliches", 18F);
            btnFour.Location = new Point(33, 325);
            btnFour.Name = "btnFour";
            btnFour.Size = new Size(100, 100);
            btnFour.TabIndex = 5;
            btnFour.Text = "4";
            btnFour.UseVisualStyleBackColor = false;
            btnFour.Click += DigitButtonClick;
            // 
            // btnFive
            // 
            btnFive.BackColor = SystemColors.Control;
            btnFive.FlatAppearance.BorderSize = 0;
            btnFive.Font = new Font("Staatliches", 18F);
            btnFive.Location = new Point(151, 325);
            btnFive.Name = "btnFive";
            btnFive.Size = new Size(100, 100);
            btnFive.TabIndex = 6;
            btnFive.Text = "5";
            btnFive.UseVisualStyleBackColor = false;
            btnFive.Click += DigitButtonClick;
            // 
            // btnSix
            // 
            btnSix.BackColor = SystemColors.Control;
            btnSix.FlatAppearance.BorderSize = 0;
            btnSix.Font = new Font("Staatliches", 18F);
            btnSix.Location = new Point(270, 325);
            btnSix.Name = "btnSix";
            btnSix.Size = new Size(100, 100);
            btnSix.TabIndex = 7;
            btnSix.Text = "6";
            btnSix.UseVisualStyleBackColor = false;
            btnSix.Click += DigitButtonClick;
            // 
            // btnMinus
            // 
            btnMinus.BackColor = Color.LightSteelBlue;
            btnMinus.FlatAppearance.BorderSize = 0;
            btnMinus.FlatStyle = FlatStyle.Flat;
            btnMinus.Font = new Font("Staatliches", 18F);
            btnMinus.Location = new Point(391, 325);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(100, 100);
            btnMinus.TabIndex = 14;
            btnMinus.Text = "-";
            btnMinus.UseVisualStyleBackColor = false;
            btnMinus.Click += OperatorButtonClick;
            // 
            // btnSeven
            // 
            btnSeven.BackColor = SystemColors.Control;
            btnSeven.FlatAppearance.BorderSize = 0;
            btnSeven.Font = new Font("Staatliches", 18F);
            btnSeven.Location = new Point(33, 209);
            btnSeven.Name = "btnSeven";
            btnSeven.Size = new Size(100, 100);
            btnSeven.TabIndex = 8;
            btnSeven.Text = "7";
            btnSeven.UseVisualStyleBackColor = false;
            btnSeven.Click += DigitButtonClick;
            // 
            // btnEight
            // 
            btnEight.BackColor = SystemColors.Control;
            btnEight.FlatAppearance.BorderSize = 0;
            btnEight.Font = new Font("Staatliches", 18F);
            btnEight.Location = new Point(151, 209);
            btnEight.Name = "btnEight";
            btnEight.Size = new Size(100, 100);
            btnEight.TabIndex = 9;
            btnEight.Text = "8";
            btnEight.UseVisualStyleBackColor = false;
            btnEight.Click += DigitButtonClick;
            // 
            // btnNine
            // 
            btnNine.BackColor = SystemColors.Control;
            btnNine.FlatAppearance.BorderSize = 0;
            btnNine.Font = new Font("Staatliches", 18F);
            btnNine.Location = new Point(270, 209);
            btnNine.Name = "btnNine";
            btnNine.Size = new Size(100, 100);
            btnNine.TabIndex = 10;
            btnNine.Text = "9";
            btnNine.UseVisualStyleBackColor = false;
            btnNine.Click += DigitButtonClick;
            // 
            // btnPlus
            // 
            btnPlus.BackColor = Color.LightSteelBlue;
            btnPlus.FlatAppearance.BorderSize = 0;
            btnPlus.FlatStyle = FlatStyle.Flat;
            btnPlus.Font = new Font("Staatliches", 18F);
            btnPlus.Location = new Point(391, 209);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(100, 100);
            btnPlus.TabIndex = 13;
            btnPlus.Text = "+";
            btnPlus.UseVisualStyleBackColor = false;
            btnPlus.Click += OperatorButtonClick;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.LightSteelBlue;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Staatliches", 18F);
            btnClear.Location = new Point(33, 142);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(218, 49);
            btnClear.TabIndex = 11;
            btnClear.Text = "c";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnBackspace
            // 
            btnBackspace.BackColor = Color.LightSteelBlue;
            btnBackspace.FlatAppearance.BorderSize = 0;
            btnBackspace.FlatStyle = FlatStyle.Flat;
            btnBackspace.Font = new Font("Staatliches", 18F);
            btnBackspace.Location = new Point(270, 142);
            btnBackspace.Name = "btnBackspace";
            btnBackspace.Size = new Size(221, 49);
            btnBackspace.TabIndex = 12;
            btnBackspace.Text = "<=";
            btnBackspace.UseVisualStyleBackColor = false;
            btnBackspace.Click += btnBackspace_Click;
            // 
            // btnMult
            // 
            btnMult.BackColor = Color.LightSteelBlue;
            btnMult.FlatAppearance.BorderSize = 0;
            btnMult.FlatStyle = FlatStyle.Flat;
            btnMult.Font = new Font("Staatliches", 18F);
            btnMult.Location = new Point(391, 443);
            btnMult.Name = "btnMult";
            btnMult.Size = new Size(100, 100);
            btnMult.TabIndex = 15;
            btnMult.Text = "*";
            btnMult.UseVisualStyleBackColor = false;
            btnMult.Click += OperatorButtonClick;
            // 
            // btnThree
            // 
            btnThree.BackColor = SystemColors.Control;
            btnThree.FlatAppearance.BorderSize = 0;
            btnThree.Font = new Font("Staatliches", 18F);
            btnThree.Location = new Point(270, 443);
            btnThree.Name = "btnThree";
            btnThree.Size = new Size(100, 100);
            btnThree.TabIndex = 4;
            btnThree.Text = "3";
            btnThree.UseVisualStyleBackColor = false;
            btnThree.Click += DigitButtonClick;
            // 
            // btnTwo
            // 
            btnTwo.BackColor = SystemColors.Control;
            btnTwo.FlatAppearance.BorderSize = 0;
            btnTwo.Font = new Font("Staatliches", 18F);
            btnTwo.Location = new Point(151, 443);
            btnTwo.Name = "btnTwo";
            btnTwo.Size = new Size(100, 100);
            btnTwo.TabIndex = 3;
            btnTwo.Text = "2";
            btnTwo.UseVisualStyleBackColor = false;
            btnTwo.Click += DigitButtonClick;
            // 
            // btnOne
            // 
            btnOne.BackColor = SystemColors.Control;
            btnOne.FlatAppearance.BorderSize = 0;
            btnOne.Font = new Font("Staatliches", 18F);
            btnOne.Location = new Point(33, 443);
            btnOne.Name = "btnOne";
            btnOne.Size = new Size(100, 100);
            btnOne.TabIndex = 2;
            btnOne.Text = "1";
            btnOne.UseVisualStyleBackColor = false;
            btnOne.Click += DigitButtonClick;
            // 
            // Calculator
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateBlue;
            ClientSize = new Size(521, 687);
            Controls.Add(btnMult);
            Controls.Add(btnThree);
            Controls.Add(btnTwo);
            Controls.Add(btnOne);
            Controls.Add(btnBackspace);
            Controls.Add(btnClear);
            Controls.Add(btnPlus);
            Controls.Add(btnNine);
            Controls.Add(btnEight);
            Controls.Add(btnSeven);
            Controls.Add(btnMinus);
            Controls.Add(btnSix);
            Controls.Add(btnFive);
            Controls.Add(btnFour);
            Controls.Add(btnDiv);
            Controls.Add(btnEquals);
            Controls.Add(btnZero);
            Controls.Add(btnDot);
            Controls.Add(tfDisplay);
            Controls.Add(lblSummary);
            Name = "Calculator";
            Padding = new Padding(25);
            Text = "Calculator";
            Load += Calculator_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSummary;
        private TextBox tfDisplay;
        private Button btnDot;
        private Button btnZero;
        private Button btnEquals;
        private Button btnDiv;
        private Button btnFour;
        private Button btnFive;
        private Button btnSix;
        private Button btnMinus;
        private Button btnSeven;
        private Button btnEight;
        private Button btnNine;
        private Button btnPlus;
        private Button btnClear;
        private Button btnBackspace;
        private Button btnMult;
        private Button btnThree;
        private Button btnTwo;
        private Button btnOne;
    }
}
