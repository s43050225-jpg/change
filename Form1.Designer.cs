namespace ChangeCalc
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
            btnCalc = new Button();
            lblChange = new Label();
            lbl = new Label();
            lstDetail = new ListBox();
            txtPrice = new TextBox();
            txtPaid = new TextBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(78, 463);
            btnCalc.Margin = new Padding(5, 5, 5, 5);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(173, 53);
            btnCalc.TabIndex = 0;
            btnCalc.Text = "計算";
            btnCalc.UseVisualStyleBackColor = true;

            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Location = new Point(536, 480);
            lblChange.Margin = new Padding(5, 0, 5, 0);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(150, 36);
            lblChange.TabIndex = 1;
            lblChange.Text = "應找：0 元";
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Location = new Point(544, 412);
            lbl.Margin = new Padding(5, 0, 5, 0);
            lbl.Name = "lbl";
            lbl.Size = new Size(142, 36);
            lbl.TabIndex = 2;
            lbl.Text = "應補 : 0 元";
            // 
            // lstDetail
            // 
            lstDetail.FormattingEnabled = true;
            lstDetail.Location = new Point(32, 42);
            lstDetail.Margin = new Padding(5, 5, 5, 5);
            lstDetail.Name = "lstDetail";
            lstDetail.Size = new Size(416, 364);
            lstDetail.TabIndex = 4;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(499, 169);
            txtPrice.Margin = new Padding(5, 5, 5, 5);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(230, 43);
            txtPrice.TabIndex = 5;
            // 
            // txtPaid
            // 
            txtPaid.Location = new Point(499, 306);
            txtPaid.Margin = new Padding(5, 5, 5, 5);
            txtPaid.Name = "txtPaid";
            txtPaid.Size = new Size(230, 43);
            txtPaid.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(544, 106);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(127, 36);
            label1.TabIndex = 7;
            label1.Text = "商品金額";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(544, 248);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(127, 36);
            label2.TabIndex = 8;
            label2.Text = "付款金額";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(17F, 36F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(755, 579);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtPaid);
            Controls.Add(txtPrice);
            Controls.Add(lstDetail);
            Controls.Add(lbl);
            Controls.Add(lblChange);
            Controls.Add(btnCalc);
            Font = new Font("Microsoft JhengHei UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 136);
            Margin = new Padding(5, 5, 5, 5);
            Name = "Form1";
            Text = "43050225 陳賢璋";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCalc;
        private Label lblChange;
        private Label lbl;
        private ListBox lstDetail;
        private TextBox txtPrice;
        private TextBox txtPaid;
        private Label label1;
        private Label label2;
    }
}
