namespace ATM
{
    partial class FormRetiro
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
            lblRETIRO.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRETIRO.Location = new Point(224, 131);
            lblRETIRO.Name = "lblRETIRO";
            lblRETIRO.Size = new Size(387, 29);
            lblRETIRO.TabIndex = 0;
            lblRETIRO.Text = "INGRESE CANTIDAD A RETIRAR";
            // 
            // txtCANTIDAD
            // 
            txtCANTIDAD.Font = new Font("Segoe UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCANTIDAD.Location = new Point(322, 253);
            txtCANTIDAD.Name = "txtCANTIDAD";
            txtCANTIDAD.ReadOnly = true;
            txtCANTIDAD.Size = new Size(186, 57);
            txtCANTIDAD.TabIndex = 1;
            // 
            // btnSINCO
            // 
            btnSINCO.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSINCO.Location = new Point(189, 344);
            btnSINCO.Name = "btnSINCO";
            btnSINCO.Size = new Size(66, 58);
            btnSINCO.TabIndex = 2;
            btnSINCO.Text = "$5";
            btnSINCO.UseVisualStyleBackColor = true;
            btnSINCO.Click += btnSINCO_Click;
            // 
            // btnDIEZ
            // 
            btnDIEZ.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDIEZ.Location = new Point(311, 344);
            btnDIEZ.Name = "btnDIEZ";
            btnDIEZ.Size = new Size(66, 59);
            btnDIEZ.TabIndex = 3;
            btnDIEZ.Text = "$10";
            btnDIEZ.UseVisualStyleBackColor = true;
            btnDIEZ.Click += btnDIEZ_Click;
            // 
            // btnVEINTE
            // 
            btnVEINTE.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVEINTE.Location = new Point(438, 344);
            btnVEINTE.Name = "btnVEINTE";
            btnVEINTE.Size = new Size(70, 59);
            btnVEINTE.TabIndex = 4;
            btnVEINTE.Text = "$20";
            btnVEINTE.UseVisualStyleBackColor = true;
            btnVEINTE.Click += btnVEINTE_Click;
            // 
            // btnSINCUENTA
            // 
            btnSINCUENTA.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSINCUENTA.Location = new Point(566, 343);
            btnSINCUENTA.Name = "btnSINCUENTA";
            btnSINCUENTA.Size = new Size(70, 59);
            btnSINCUENTA.TabIndex = 5;
            btnSINCUENTA.Text = "$50";
            btnSINCUENTA.UseVisualStyleBackColor = true;
            btnSINCUENTA.Click += btnSINCUENTA_Click;
            // 
            // btnSIEN
            // 
            btnSIEN.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSIEN.Location = new Point(701, 341);
            btnSIEN.Name = "btnSIEN";
            btnSIEN.Size = new Size(70, 61);
            btnSIEN.TabIndex = 6;
            btnSIEN.Text = "$100";
            btnSIEN.UseVisualStyleBackColor = true;
            btnSIEN.Click += btnSIEN_Click;
            // 
            // btnRETIRAR
            // 
            btnRETIRAR.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRETIRAR.Location = new Point(353, 468);
            btnRETIRAR.Name = "btnRETIRAR";
            btnRETIRAR.Size = new Size(145, 56);
            btnRETIRAR.TabIndex = 7;
            btnRETIRAR.Text = "RETIRAR";
            btnRETIRAR.UseVisualStyleBackColor = true;
            // 
            // btnLIMPIARR
            // 
            btnLIMPIARR.Font = new Font("Arial Narrow", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLIMPIARR.Location = new Point(171, 282);
            btnLIMPIARR.Name = "btnLIMPIARR";
            btnLIMPIARR.Size = new Size(145, 30);
            btnLIMPIARR.TabIndex = 8;
            btnLIMPIARR.Text = "LIMPIAR TODO";
            btnLIMPIARR.UseVisualStyleBackColor = true;
            btnLIMPIARR.Click += btnLIMPIARR_Click;
            // 
            // btnREGRESAR
            // 
            btnREGRESAR.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnREGRESAR.Location = new Point(701, 612);
            btnREGRESAR.Name = "btnREGRESAR";
            btnREGRESAR.Size = new Size(146, 37);
            btnREGRESAR.TabIndex = 9;
            btnREGRESAR.Text = "REGRESAR";
            btnREGRESAR.UseVisualStyleBackColor = true;
            btnREGRESAR.Click += btnREGRESAR_Click;
            // 
            // btnUNO
            // 
            btnUNO.Font = new Font("Arial Narrow", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUNO.Location = new Point(76, 344);
            btnUNO.Name = "btnUNO";
            btnUNO.Size = new Size(66, 59);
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
            ClientSize = new Size(872, 678);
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