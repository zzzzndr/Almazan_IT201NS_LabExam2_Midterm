namespace Surname_Section_LabExam2_Midterm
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
            this.btnReset = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.txtChange = new System.Windows.Forms.TextBox();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbOrderType = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtReceipt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.btnRoyal = new System.Windows.Forms.Button();
            this.btnTapa = new System.Windows.Forms.Button();
            this.btnBurger = new System.Windows.Forms.Button();
            this.btnChicken = new System.Windows.Forms.Button();
            this.btnSpaghetti = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.Maroon;
            this.btnReset.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(564, 392);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(169, 61);
            this.btnReset.TabIndex = 48;
            this.btnReset.Text = "RESET ORDER";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.btnPrint.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(564, 325);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(169, 61);
            this.btnPrint.TabIndex = 47;
            this.btnPrint.Text = "PRINT RECEIPT";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // txtChange
            // 
            this.txtChange.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtChange.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtChange.Location = new System.Drawing.Point(189, 422);
            this.txtChange.Name = "txtChange";
            this.txtChange.ReadOnly = true;
            this.txtChange.Size = new System.Drawing.Size(323, 31);
            this.txtChange.TabIndex = 46;
            this.txtChange.Text = "0.00";
            // 
            // txtAmount
            // 
            this.txtAmount.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount.Location = new System.Drawing.Point(189, 381);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(323, 31);
            this.txtAmount.TabIndex = 45;
            // 
            // txtTotal
            // 
            this.txtTotal.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtTotal.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotal.Location = new System.Drawing.Point(189, 338);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.ReadOnly = true;
            this.txtTotal.Size = new System.Drawing.Size(323, 31);
            this.txtTotal.TabIndex = 44;
            this.txtTotal.Text = "0.00";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Bauhaus 93", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label7.Location = new System.Drawing.Point(22, 424);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(94, 24);
            this.label7.TabIndex = 43;
            this.label7.Text = "CHANGE:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Bauhaus 93", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label6.Location = new System.Drawing.Point(22, 383);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(149, 24);
            this.label6.TabIndex = 42;
            this.label6.Text = "AMOUNT PAID:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Bauhaus 93", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label5.Location = new System.Drawing.Point(22, 343);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 24);
            this.label5.TabIndex = 41;
            this.label5.Text = "TOTAL:";
            // 
            // cmbOrderType
            // 
            this.cmbOrderType.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbOrderType.FormattingEnabled = true;
            this.cmbOrderType.Items.AddRange(new object[] {
            "Dine-In",
            "Take-Out"});
            this.cmbOrderType.Location = new System.Drawing.Point(660, 22);
            this.cmbOrderType.Name = "cmbOrderType";
            this.cmbOrderType.Size = new System.Drawing.Size(117, 31);
            this.cmbOrderType.TabIndex = 40;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Bauhaus 93", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label4.Location = new System.Drawing.Point(519, 24);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(139, 24);
            this.label4.TabIndex = 39;
            this.label4.Text = "Type of Order";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(518, 257);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 29);
            this.label3.TabIndex = 38;
            // 
            // txtReceipt
            // 
            this.txtReceipt.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtReceipt.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReceipt.Location = new System.Drawing.Point(17, 61);
            this.txtReceipt.Multiline = true;
            this.txtReceipt.Name = "txtReceipt";
            this.txtReceipt.ReadOnly = true;
            this.txtReceipt.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReceipt.Size = new System.Drawing.Size(490, 252);
            this.txtReceipt.TabIndex = 35;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Bauhaus 93", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(12, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(501, 36);
            this.label1.TabIndex = 25;
            this.label1.Text = "4JEE FOOD INC.  POINT OF SALES";
            // 
            // button4
            // 
            this.button4.BackgroundImage = global::Surname_Section_LabExam2_Midterm.Properties.Resources.pngtree_water_bottle_png_image_20750613;
            this.button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button4.Location = new System.Drawing.Point(528, 61);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(79, 70);
            this.button4.TabIndex = 52;
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button3
            // 
            this.button3.BackgroundImage = global::Surname_Section_LabExam2_Midterm.Properties.Resources.pngtree_soda_bubbles_in_a_cola_with_ice_glass_coolness_png_image_13649235;
            this.button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button3.Location = new System.Drawing.Point(613, 61);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(79, 70);
            this.button3.TabIndex = 51;
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnRoyal
            // 
            this.btnRoyal.BackgroundImage = global::Surname_Section_LabExam2_Midterm.Properties.Resources.pngtree_glass_of_iced_tea_with_peach_png_image_15148695;
            this.btnRoyal.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRoyal.Location = new System.Drawing.Point(698, 61);
            this.btnRoyal.Name = "btnRoyal";
            this.btnRoyal.Size = new System.Drawing.Size(79, 70);
            this.btnRoyal.TabIndex = 34;
            this.btnRoyal.UseVisualStyleBackColor = true;
            this.btnRoyal.Click += new System.EventHandler(this.btnRoyal_Click);
            // 
            // btnTapa
            // 
            this.btnTapa.BackgroundImage = global::Surname_Section_LabExam2_Midterm.Properties.Resources.pngtree_stir_fried_instant_noodles_png_image_20428161;
            this.btnTapa.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnTapa.Location = new System.Drawing.Point(660, 228);
            this.btnTapa.Name = "btnTapa";
            this.btnTapa.Size = new System.Drawing.Size(117, 85);
            this.btnTapa.TabIndex = 30;
            this.btnTapa.UseVisualStyleBackColor = true;
            this.btnTapa.Click += new System.EventHandler(this.btnTapa_Click);
            // 
            // btnBurger
            // 
            this.btnBurger.BackgroundImage = global::Surname_Section_LabExam2_Midterm.Properties.Resources.pngtree_delicious_fast_food_platter_with_pizza_burgers_and_fries_png_image_16503580;
            this.btnBurger.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBurger.Location = new System.Drawing.Point(532, 228);
            this.btnBurger.Name = "btnBurger";
            this.btnBurger.Size = new System.Drawing.Size(117, 85);
            this.btnBurger.TabIndex = 29;
            this.btnBurger.UseVisualStyleBackColor = true;
            this.btnBurger.Click += new System.EventHandler(this.btnBurger_Click);
            // 
            // btnChicken
            // 
            this.btnChicken.BackgroundImage = global::Surname_Section_LabExam2_Midterm.Properties.Resources.pngtree_healthy_food_plate_with_fruits_and_vegetables_png_image_16010934;
            this.btnChicken.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnChicken.Location = new System.Drawing.Point(660, 137);
            this.btnChicken.Name = "btnChicken";
            this.btnChicken.Size = new System.Drawing.Size(117, 85);
            this.btnChicken.TabIndex = 27;
            this.btnChicken.UseVisualStyleBackColor = true;
            this.btnChicken.Click += new System.EventHandler(this.btnChicken_Click);
            // 
            // btnSpaghetti
            // 
            this.btnSpaghetti.BackgroundImage = global::Surname_Section_LabExam2_Midterm.Properties.Resources._54_547709_eggwich_group_plate_path_fast_food;
            this.btnSpaghetti.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSpaghetti.Location = new System.Drawing.Point(532, 137);
            this.btnSpaghetti.Name = "btnSpaghetti";
            this.btnSpaghetti.Size = new System.Drawing.Size(117, 85);
            this.btnSpaghetti.TabIndex = 26;
            this.btnSpaghetti.UseVisualStyleBackColor = true;
            this.btnSpaghetti.Click += new System.EventHandler(this.btnSpaghetti_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(807, 491);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.txtChange);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.txtTotal);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cmbOrderType);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnRoyal);
            this.Controls.Add(this.btnTapa);
            this.Controls.Add(this.btnBurger);
            this.Controls.Add(this.btnChicken);
            this.Controls.Add(this.btnSpaghetti);
            this.Controls.Add(this.txtReceipt);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.TextBox txtChange;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbOrderType;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnRoyal;
        private System.Windows.Forms.Button btnTapa;
        private System.Windows.Forms.Button btnBurger;
        private System.Windows.Forms.Button btnChicken;
        private System.Windows.Forms.Button btnSpaghetti;
        private System.Windows.Forms.TextBox txtReceipt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
    }
}

