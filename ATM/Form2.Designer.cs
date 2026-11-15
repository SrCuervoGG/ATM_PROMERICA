namespace ATM
{
    partial class Form2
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
            lblBIENVENIDO = new Label();
            btnEFECTIVO = new Button();
            btnDEPOSITO = new Button();
            btnREGRESAR = new Button();
            lblTIPOOP = new Label();
            label1 = new Label();
            lblSaldo = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblBIENVENIDO
            // 
            lblBIENVENIDO.AutoSize = true;
            lblBIENVENIDO.Font = new Font("Segoe UI", 72F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblBIENVENIDO.ForeColor = Color.CornflowerBlue;
            lblBIENVENIDO.ImageAlign = ContentAlignment.TopCenter;
            lblBIENVENIDO.Location = new Point(247, 55);
            lblBIENVENIDO.Name = "lblBIENVENIDO";
            lblBIENVENIDO.Size = new Size(641, 128);
            lblBIENVENIDO.TabIndex = 0;
            lblBIENVENIDO.Text = "BIENVENIDO";
            // 
            // btnEFECTIVO
            // 
            btnEFECTIVO.BackColor = Color.MediumSpringGreen;
            btnEFECTIVO.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEFECTIVO.Location = new Point(510, 285);
            btnEFECTIVO.Name = "btnEFECTIVO";
            btnEFECTIVO.Size = new Size(351, 90);
            btnEFECTIVO.TabIndex = 2;
            btnEFECTIVO.Text = "$ Retiro";
            btnEFECTIVO.UseVisualStyleBackColor = false;
            btnEFECTIVO.Click += btnEFECTIVO_Click;
            // 
            // btnDEPOSITO
            // 
            btnDEPOSITO.BackColor = Color.MediumAquamarine;
            btnDEPOSITO.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDEPOSITO.ForeColor = SystemColors.ControlText;
            btnDEPOSITO.Location = new Point(510, 402);
            btnDEPOSITO.Name = "btnDEPOSITO";
            btnDEPOSITO.Size = new Size(351, 90);
            btnDEPOSITO.TabIndex = 3;
            btnDEPOSITO.Text = "Depósito";
            btnDEPOSITO.UseVisualStyleBackColor = false;
            btnDEPOSITO.Click += btnDEPOSITO_Click;
            // 
            // btnREGRESAR
            // 
            btnREGRESAR.BackColor = SystemColors.ButtonFace;
            btnREGRESAR.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnREGRESAR.ForeColor = SystemColors.ActiveCaptionText;
            btnREGRESAR.Location = new Point(621, 779);
            btnREGRESAR.Name = "btnREGRESAR";
            btnREGRESAR.Size = new Size(129, 41);
            btnREGRESAR.TabIndex = 4;
            btnREGRESAR.Text = "REGRESAR";
            btnREGRESAR.UseVisualStyleBackColor = false;
            btnREGRESAR.Click += btnREGRESAR_Click;
            // 
            // lblTIPOOP
            // 
            lblTIPOOP.AutoSize = true;
            lblTIPOOP.Font = new Font("Segoe UI Semibold", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTIPOOP.Location = new Point(448, 202);
            lblTIPOOP.Name = "lblTIPOOP";
            lblTIPOOP.Size = new Size(475, 40);
            lblTIPOOP.TabIndex = 5;
            lblTIPOOP.Text = "SELECCIONA  TIPO DE OPERACIÓN";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(574, 531);
            label1.Name = "label1";
            label1.Size = new Size(222, 32);
            label1.TabIndex = 6;
            label1.Text = "TU SALDO ACTUAL";
            // 
            // lblSaldo
            // 
            lblSaldo.BorderStyle = BorderStyle.Fixed3D;
            lblSaldo.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSaldo.Location = new Point(607, 576);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(157, 50);
            lblSaldo.TabIndex = 7;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(35, 34);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(178, 180);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(1297, 672);
            Controls.Add(pictureBox1);
            Controls.Add(lblSaldo);
            Controls.Add(label1);
            Controls.Add(lblTIPOOP);
            Controls.Add(btnREGRESAR);
            Controls.Add(btnDEPOSITO);
            Controls.Add(btnEFECTIVO);
            Controls.Add(lblBIENVENIDO);
            Name = "Form2";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBIENVENIDO;
        private Button btnEFECTIVO;
        private Button btnDEPOSITO;
        private Button btnREGRESAR;
        private Label lblTIPOOP;
        private Label label1;
        private Label lblSaldo;
        private PictureBox pictureBox1;
    }
}