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
            lblRETIRO.Font = new Font("Arial", 45F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRETIRO.Location = new Point(195, 48);
            lblRETIRO.Name = "lblRETIRO";
            lblRETIRO.Size = new Size(960, 70);
            lblRETIRO.TabIndex = 0;
            lblRETIRO.Text = "INGRESE CANTIDAD A RETIRAR";
            // 
            // txtCANTIDAD
            // 
            txtCANTIDAD.Font = new Font("Segoe UI", 39.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCANTIDAD.Location = new Point(575, 197);
            txtCANTIDAD.Name = "txtCANTIDAD";
            txtCANTIDAD.ReadOnly = true;
            txtCANTIDAD.Size = new Size(259, 78);
            txtCANTIDAD.TabIndex = 1;
            // 
            // btnSINCO
            // 
            btnSINCO.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            btnSINCO.Location = new Point(440, 325);
            btnSINCO.Name = "btnSINCO";
            btnSINCO.Size = new Size(92, 90);
            btnSINCO.TabIndex = 2;
            btnSINCO.Text = "$5";
            btnSINCO.UseVisualStyleBackColor = true;
            btnSINCO.Click += btnSINCO_Click;
            // 
            // btnDIEZ
            // 
            btnDIEZ.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            btnDIEZ.Location = new Point(575, 326);
            btnDIEZ.Name = "btnDIEZ";
            btnDIEZ.Size = new Size(92, 89);
            btnDIEZ.TabIndex = 3;
            btnDIEZ.Text = "$10";
            btnDIEZ.UseVisualStyleBackColor = true;
            btnDIEZ.Click += btnDIEZ_Click;
            // 
            // btnVEINTE
            // 
            btnVEINTE.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            btnVEINTE.Location = new Point(742, 327);
            btnVEINTE.Name = "btnVEINTE";
            btnVEINTE.Size = new Size(92, 88);
            btnVEINTE.TabIndex = 4;
            btnVEINTE.Text = "$20";
            btnVEINTE.UseVisualStyleBackColor = true;
            btnVEINTE.Click += btnVEINTE_Click;
            // 
            // btnSINCUENTA
            // 
            btnSINCUENTA.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            btnSINCUENTA.Location = new Point(880, 328);
            btnSINCUENTA.Name = "btnSINCUENTA";
            btnSINCUENTA.Size = new Size(92, 87);
            btnSINCUENTA.TabIndex = 5;
            btnSINCUENTA.Text = "$50";
            btnSINCUENTA.UseVisualStyleBackColor = true;
            btnSINCUENTA.Click += btnSINCUENTA_Click;
            // 
            // btnSIEN
            // 
            btnSIEN.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            btnSIEN.Location = new Point(1019, 324);
            btnSIEN.Name = "btnSIEN";
            btnSIEN.Size = new Size(109, 87);
            btnSIEN.TabIndex = 6;
            btnSIEN.Text = "$100";
            btnSIEN.UseVisualStyleBackColor = true;
            btnSIEN.Click += btnSIEN_Click;
            // 
            // btnRETIRAR
            // 
            btnRETIRAR.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRETIRAR.Location = new Point(601, 462);
            btnRETIRAR.Name = "btnRETIRAR";
            btnRETIRAR.Size = new Size(213, 60);
            btnRETIRAR.TabIndex = 7;
            btnRETIRAR.Text = "RETIRAR";
            btnRETIRAR.UseVisualStyleBackColor = true;
            btnRETIRAR.Click += btnCONFIRMAR_Click;
            // 
            // btnLIMPIARR
            // 
            btnLIMPIARR.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLIMPIARR.Location = new Point(376, 233);
            btnLIMPIARR.Name = "btnLIMPIARR";
            btnLIMPIARR.Size = new Size(173, 42);
            btnLIMPIARR.TabIndex = 8;
            btnLIMPIARR.Text = "LIMPIAR";
            btnLIMPIARR.UseVisualStyleBackColor = true;
            btnLIMPIARR.Click += btnLIMPIARR_Click;
            // 
            // btnREGRESAR
            // 
            btnREGRESAR.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnREGRESAR.Location = new Point(991, 586);
            btnREGRESAR.Name = "btnREGRESAR";
            btnREGRESAR.Size = new Size(164, 45);
            btnREGRESAR.TabIndex = 9;
            btnREGRESAR.Text = "REGRESAR";
            btnREGRESAR.UseVisualStyleBackColor = true;
            btnREGRESAR.Click += btnREGRESAR_Click;
            // 
            // btnUNO
            // 
            btnUNO.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            btnUNO.Location = new Point(310, 324);
            btnUNO.Name = "btnUNO";
            btnUNO.Size = new Size(92, 90);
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
            ClientSize = new Size(1370, 684);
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
            WindowState = FormWindowState.Maximized;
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