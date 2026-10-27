namespace ATM
{
    partial class DEPOSITO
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
            label1 = new Label();
            txtCANTIDAD = new TextBox();
            btnLIMPIARRR = new Button();
            btnUNOO = new Button();
            btnSINCOO = new Button();
            btnDIEESS = new Button();
            btnVEINTEE = new Button();
            btnSINCUENTAA = new Button();
            btnSIENNN = new Button();
            btnDEPOSITAR = new Button();
            btnREGRESARRR = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(104, 19);
            label1.Name = "label1";
            label1.Size = new Size(621, 50);
            label1.TabIndex = 0;
            label1.Text = "INGRESE CANTIDAD A DEPOSITAR";
            // 
            // txtCANTIDAD
            // 
            txtCANTIDAD.Font = new Font("Segoe UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCANTIDAD.Location = new Point(303, 157);
            txtCANTIDAD.Name = "txtCANTIDAD";
            txtCANTIDAD.Size = new Size(211, 57);
            txtCANTIDAD.TabIndex = 1;
            // 
            // btnLIMPIARRR
            // 
            btnLIMPIARRR.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLIMPIARRR.Location = new Point(188, 180);
            btnLIMPIARRR.Name = "btnLIMPIARRR";
            btnLIMPIARRR.Size = new Size(97, 34);
            btnLIMPIARRR.TabIndex = 2;
            btnLIMPIARRR.Text = "LIMPIAR";
            btnLIMPIARRR.UseVisualStyleBackColor = true;
            btnLIMPIARRR.Click += btnLIMPIARRR_Click;
            // 
            // btnUNOO
            // 
            btnUNOO.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUNOO.Location = new Point(104, 272);
            btnUNOO.Name = "btnUNOO";
            btnUNOO.Size = new Size(72, 63);
            btnUNOO.TabIndex = 3;
            btnUNOO.Text = "$1";
            btnUNOO.UseVisualStyleBackColor = true;
            btnUNOO.Click += btnUNOO_Click;
            // 
            // btnSINCOO
            // 
            btnSINCOO.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSINCOO.Location = new Point(303, 272);
            btnSINCOO.Name = "btnSINCOO";
            btnSINCOO.Size = new Size(72, 63);
            btnSINCOO.TabIndex = 4;
            btnSINCOO.Text = "$5";
            btnSINCOO.UseVisualStyleBackColor = true;
            btnSINCOO.Click += btnSINCOO_Click;
            // 
            // btnDIEESS
            // 
            btnDIEESS.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDIEESS.Location = new Point(203, 272);
            btnDIEESS.Name = "btnDIEESS";
            btnDIEESS.Size = new Size(72, 63);
            btnDIEESS.TabIndex = 5;
            btnDIEESS.Text = "$10";
            btnDIEESS.UseVisualStyleBackColor = true;
            btnDIEESS.Click += btnDIEESS_Click;
            // 
            // btnVEINTEE
            // 
            btnVEINTEE.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVEINTEE.Location = new Point(442, 272);
            btnVEINTEE.Name = "btnVEINTEE";
            btnVEINTEE.Size = new Size(72, 63);
            btnVEINTEE.TabIndex = 6;
            btnVEINTEE.Text = "$20";
            btnVEINTEE.UseVisualStyleBackColor = true;
            btnVEINTEE.Click += btnVEINTEE_Click;
            // 
            // btnSINCUENTAA
            // 
            btnSINCUENTAA.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSINCUENTAA.Location = new Point(548, 272);
            btnSINCUENTAA.Name = "btnSINCUENTAA";
            btnSINCUENTAA.Size = new Size(72, 63);
            btnSINCUENTAA.TabIndex = 7;
            btnSINCUENTAA.Text = "$50";
            btnSINCUENTAA.UseVisualStyleBackColor = true;
            btnSINCUENTAA.Click += btnSINCUENTAA_Click;
            // 
            // btnSIENNN
            // 
            btnSIENNN.BackColor = SystemColors.ButtonHighlight;
            btnSIENNN.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSIENNN.Location = new Point(653, 272);
            btnSIENNN.Name = "btnSIENNN";
            btnSIENNN.Size = new Size(72, 63);
            btnSIENNN.TabIndex = 8;
            btnSIENNN.Text = "$100";
            btnSIENNN.UseVisualStyleBackColor = false;
            btnSIENNN.Click += btnSIENNN_Click;
            // 
            // btnDEPOSITAR
            // 
            btnDEPOSITAR.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDEPOSITAR.Location = new Point(329, 380);
            btnDEPOSITAR.Name = "btnDEPOSITAR";
            btnDEPOSITAR.Size = new Size(161, 64);
            btnDEPOSITAR.TabIndex = 9;
            btnDEPOSITAR.Text = "DEPOSITAR";
            btnDEPOSITAR.UseVisualStyleBackColor = true;
            btnDEPOSITAR.Click += btnDEPOSITAR_Click;
            // 
            // btnREGRESARRR
            // 
            btnREGRESARRR.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnREGRESARRR.Location = new Point(602, 474);
            btnREGRESARRR.Name = "btnREGRESARRR";
            btnREGRESARRR.Size = new Size(123, 37);
            btnREGRESARRR.TabIndex = 10;
            btnREGRESARRR.Text = "REGRESAR";
            btnREGRESARRR.UseVisualStyleBackColor = true;
            btnREGRESARRR.Click += btnREGRESARRR_Click;
            // 
            // DEPOSITO
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(833, 560);
            Controls.Add(btnREGRESARRR);
            Controls.Add(btnDEPOSITAR);
            Controls.Add(btnSIENNN);
            Controls.Add(btnSINCUENTAA);
            Controls.Add(btnVEINTEE);
            Controls.Add(btnDIEESS);
            Controls.Add(btnSINCOO);
            Controls.Add(btnUNOO);
            Controls.Add(btnLIMPIARRR);
            Controls.Add(txtCANTIDAD);
            Controls.Add(label1);
            Name = "DEPOSITO";
            Text = "DEPOSITO";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtCANTIDAD;
        private Button btnLIMPIARRR;
        private Button btnUNOO;
        private Button btnSINCOO;
        private Button btnDIEESS;
        private Button btnVEINTEE;
        private Button btnSINCUENTAA;
        private Button btnSIENNN;
        private Button btnDEPOSITAR;
        private Button btnREGRESARRR;
    }
}