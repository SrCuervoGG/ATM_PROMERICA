namespace ATM
{
    partial class FormRetiro
    {
        private System.ComponentModel.IContainer components = null;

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
            lblRETIRO = new Label();
            txtCANTIDAD = new TextBox();
            btnSINCO = new Button();
            btnDIEZ = new Button();
            btnVEINTE = new Button();
            btnSINCUENTA = new Button();
            btnSIEN = new Button();
            btnRETIRAR = new Button();
            btnLIMPIARR = new Button();
            btnREGRESAR = new Button();
            btnUNO = new Button();
            SuspendLayout();
            // 
            // lblRETIRO
            // 
            lblRETIRO.AutoSize = true;
            lblRETIRO.Font = new Font("Arial", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRETIRO.Location = new Point(94, 40);
            lblRETIRO.Name = "lblRETIRO";
            lblRETIRO.Size = new Size(600, 44);
            lblRETIRO.TabIndex = 0;
            lblRETIRO.Text = "INGRESE CANTIDAD A RETIRAR";
            // 
            // txtCANTIDAD
            // 
            txtCANTIDAD.Font = new Font("Segoe UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCANTIDAD.Location = new Point(297, 163);
            txtCANTIDAD.Name = "txtCANTIDAD";
            txtCANTIDAD.ReadOnly = true;
            txtCANTIDAD.Size = new Size(186, 57);
            txtCANTIDAD.TabIndex = 1;
            // 
            // btnSINCO
            // 
            btnSINCO.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSINCO.Location = new Point(187, 258);
            btnSINCO.Name = "btnSINCO";
            btnSINCO.Size = new Size(64, 60);
            btnSINCO.TabIndex = 2;
            btnSINCO.Text = "$5";
            btnSINCO.UseVisualStyleBackColor = true;
            btnSINCO.Click += btnSINCO_Click;
            // 
            // btnDIEZ
            // 
            btnDIEZ.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDIEZ.Location = new Point(297, 257);
            btnDIEZ.Name = "btnDIEZ";
            btnDIEZ.Size = new Size(64, 59);
            btnDIEZ.TabIndex = 3;
            btnDIEZ.Text = "$10";
            btnDIEZ.UseVisualStyleBackColor = true;
            btnDIEZ.Click += btnDIEZ_Click;
            // 
            // btnVEINTE
            // 
            btnVEINTE.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVEINTE.Location = new Point(419, 257);
            btnVEINTE.Name = "btnVEINTE";
            btnVEINTE.Size = new Size(64, 58);
            btnVEINTE.TabIndex = 4;
            btnVEINTE.Text = "$20";
            btnVEINTE.UseVisualStyleBackColor = true;
            btnVEINTE.Click += btnVEINTE_Click;
            // 
            // btnSINCUENTA
            // 
            btnSINCUENTA.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSINCUENTA.Location = new Point(521, 257);
            btnSINCUENTA.Name = "btnSINCUENTA";
            btnSINCUENTA.Size = new Size(64, 57);
            btnSINCUENTA.TabIndex = 5;
            btnSINCUENTA.Text = "$50";
            btnSINCUENTA.UseVisualStyleBackColor = true;
            btnSINCUENTA.Click += btnSINCUENTA_Click;
            // 
            // btnSIEN
            // 
            btnSIEN.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSIEN.Location = new Point(621, 257);
            btnSIEN.Name = "btnSIEN";
            btnSIEN.Size = new Size(73, 57);
            btnSIEN.TabIndex = 6;
            btnSIEN.Text = "$100";
            btnSIEN.UseVisualStyleBackColor = true;
            btnSIEN.Click += btnSIEN_Click;
            // 
            // btnRETIRAR
            // 
            btnRETIRAR.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRETIRAR.Location = new Point(319, 364);
            btnRETIRAR.Name = "btnRETIRAR";
            btnRETIRAR.Size = new Size(145, 56);
            btnRETIRAR.TabIndex = 7;
            btnRETIRAR.Text = "RETIRAR";
            btnRETIRAR.UseVisualStyleBackColor = true;
            btnRETIRAR.Click += btnCONFIRMAR_Click;
            // 
            // btnLIMPIARR
            // 
            btnLIMPIARR.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLIMPIARR.Location = new Point(133, 185);
            btnLIMPIARR.Name = "btnLIMPIARR";
            btnLIMPIARR.Size = new Size(145, 35);
            btnLIMPIARR.TabIndex = 8;
            btnLIMPIARR.Text = "LIMPIAR";
            btnLIMPIARR.UseVisualStyleBackColor = true;
            btnLIMPIARR.Click += btnLIMPIARR_Click;
            // 
            // btnREGRESAR
            // 
            btnREGRESAR.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnREGRESAR.Location = new Point(532, 471);
            btnREGRESAR.Name = "btnREGRESAR";
            btnREGRESAR.Size = new Size(146, 37);
            btnREGRESAR.TabIndex = 9;
            btnREGRESAR.Text = "REGRESAR";
            btnREGRESAR.UseVisualStyleBackColor = true;
            btnREGRESAR.Click += btnREGRESAR_Click;
            // 
            // btnUNO
            // 
            btnUNO.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUNO.Location = new Point(78, 258);
            btnUNO.Name = "btnUNO";
            btnUNO.Size = new Size(64, 60);
            btnUNO.TabIndex = 10;
            btnUNO.Text = "$1";
            btnUNO.UseVisualStyleBackColor = true;
            btnUNO.Click += btnUNO_Click;
            // 
            // FormRetiro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(773, 544);
            Controls.Add(btnUNO);
            Controls.Add(btnREGRESAR);
            Controls.Add(btnLIMPIARR);
            Controls.Add(btnRETIRAR);
            Controls.Add(btnSIEN);
            Controls.Add(btnSINCUENTA);
            Controls.Add(btnVEINTE);
            Controls.Add(btnDIEZ);
            Controls.Add(btnSINCO);
            Controls.Add(txtCANTIDAD);
            Controls.Add(lblRETIRO);
            Name = "FormRetiro";
            Text = "FormRetiro";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRETIRO;
        private TextBox txtCANTIDAD;
        private Button btnSINCO;
        private Button btnDIEZ;
        private Button btnVEINTE;
        private Button btnSINCUENTA;
        private Button btnSIEN;
        private Button btnRETIRAR;
        private Button btnLIMPIARR;
        private Button btnREGRESAR;
        private Button btnUNO;
    }
}