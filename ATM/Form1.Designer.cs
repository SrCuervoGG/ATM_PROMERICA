namespace ATM
{
    partial class Form1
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
            TME = new Label();
            lblUSUARIO = new Label();
            lblPIN = new Label();
            txtUSUARIO = new TextBox();
            txtPIN = new TextBox();
            btnLIMPIAR = new Button();
            btnINGRESAR = new Button();
            SuspendLayout();
            // 
            // TME
            // 
            TME.AutoSize = true;
            TME.BackColor = SystemColors.GradientInactiveCaption;
            TME.ForeColor = Color.CornflowerBlue;
            TME.Location = new Point(385, 94);
            TME.Margin = new Padding(6, 0, 6, 0);
            TME.Name = "TME";
            TME.Size = new Size(213, 32);
            TME.TabIndex = 0;
            TME.Text = "ATM PROMERICA";
            // 
            // lblUSUARIO
            // 
            lblUSUARIO.AutoSize = true;
            lblUSUARIO.Font = new Font("Segoe UI Symbol", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUSUARIO.Location = new Point(140, 241);
            lblUSUARIO.Name = "lblUSUARIO";
            lblUSUARIO.Size = new Size(90, 25);
            lblUSUARIO.TabIndex = 1;
            lblUSUARIO.Text = "USUARIO";
            // 
            // lblPIN
            // 
            lblPIN.AutoSize = true;
            lblPIN.Font = new Font("Segoe UI Symbol", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPIN.Location = new Point(140, 310);
            lblPIN.Name = "lblPIN";
            lblPIN.Size = new Size(42, 25);
            lblPIN.TabIndex = 2;
            lblPIN.Text = "PIN";
            // 
            // txtUSUARIO
            // 
            txtUSUARIO.Font = new Font("Segoe UI Symbol", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            txtUSUARIO.Location = new Point(274, 243);
            txtUSUARIO.Name = "txtUSUARIO";
            txtUSUARIO.Size = new Size(546, 27);
            txtUSUARIO.TabIndex = 3;
            // 
            // txtPIN
            // 
            txtPIN.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            txtPIN.Location = new Point(274, 306);
            txtPIN.Name = "txtPIN";
            txtPIN.PasswordChar = '*';
            txtPIN.Size = new Size(254, 29);
            txtPIN.TabIndex = 4;
            txtPIN.KeyPress += txtPIN_KeyPress;
            // 
            // btnLIMPIAR
            // 
            btnLIMPIAR.Font = new Font("Segoe UI Symbol", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLIMPIAR.Location = new Point(274, 372);
            btnLIMPIAR.Name = "btnLIMPIAR";
            btnLIMPIAR.Size = new Size(134, 43);
            btnLIMPIAR.TabIndex = 5;
            btnLIMPIAR.Text = "LIMPIAR";
            btnLIMPIAR.UseVisualStyleBackColor = true;
            btnLIMPIAR.Click += btnLIMPIAR_Click;
            // 
            // btnINGRESAR
            // 
            btnINGRESAR.Font = new Font("Segoe UI Symbol", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnINGRESAR.Location = new Point(385, 570);
            btnINGRESAR.Name = "btnINGRESAR";
            btnINGRESAR.Size = new Size(188, 44);
            btnINGRESAR.TabIndex = 6;
            btnINGRESAR.Text = "INGRESAR";
            btnINGRESAR.UseVisualStyleBackColor = true;
            btnINGRESAR.Click += btnINGRESAR_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(14F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(1025, 851);
            Controls.Add(TME);
            Controls.Add(btnINGRESAR);
            Controls.Add(btnLIMPIAR);
            Controls.Add(txtPIN);
            Controls.Add(txtUSUARIO);
            Controls.Add(lblPIN);
            Controls.Add(lblUSUARIO);
            Font = new Font("Segoe UI Symbol", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.ActiveCaptionText;
            Margin = new Padding(6);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label TME;
        private Label lblUSUARIO;
        private Label lblPIN;
        private TextBox txtUSUARIO;
        private TextBox txtPIN;
        private Button btnLIMPIAR;
        private Button btnINGRESAR;
    }
}
