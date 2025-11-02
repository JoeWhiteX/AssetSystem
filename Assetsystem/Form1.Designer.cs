namespace Assetsystem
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
            btnTestConnection = new Button();
            btnAddAsset = new Button();
            txtAssetName = new TextBox();
            label1 = new Label();
            txtNotes = new TextBox();
            dtpPurchaseDate = new DateTimePicker();
            label2 = new Label();
            SuspendLayout();
            // 
            // btnTestConnection
            // 
            btnTestConnection.Location = new Point(694, 388);
            btnTestConnection.Name = "btnTestConnection";
            btnTestConnection.Size = new Size(94, 29);
            btnTestConnection.TabIndex = 0;
            btnTestConnection.Text = "btnTestConnection";
            btnTestConnection.UseVisualStyleBackColor = true;
            btnTestConnection.Click += btnTestConnection_Click;
            // 
            // btnAddAsset
            // 
            btnAddAsset.Location = new Point(36, 388);
            btnAddAsset.Name = "btnAddAsset";
            btnAddAsset.Size = new Size(94, 29);
            btnAddAsset.TabIndex = 1;
            btnAddAsset.Text = "button1";
            btnAddAsset.UseVisualStyleBackColor = true;
            btnAddAsset.Click += btnAddAsset_Click;
            // 
            // txtAssetName
            // 
            txtAssetName.Location = new Point(51, 45);
            txtAssetName.Name = "txtAssetName";
            txtAssetName.Size = new Size(125, 27);
            txtAssetName.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(195, 48);
            label1.Name = "label1";
            label1.Size = new Size(88, 20);
            label1.TabIndex = 3;
            label1.Text = "Asset Name";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(51, 157);
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(125, 27);
            txtNotes.TabIndex = 10;
            // 
            // dtpPurchaseDate
            // 
            dtpPurchaseDate.Location = new Point(51, 102);
            dtpPurchaseDate.Name = "dtpPurchaseDate";
            dtpPurchaseDate.Size = new Size(250, 27);
            dtpPurchaseDate.TabIndex = 12;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(203, 158);
            label2.Name = "label2";
            label2.Size = new Size(87, 20);
            label2.TabIndex = 13;
            label2.Text = "Asset Notes";
            label2.Click += label2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(dtpPurchaseDate);
            Controls.Add(txtNotes);
            Controls.Add(label1);
            Controls.Add(txtAssetName);
            Controls.Add(btnAddAsset);
            Controls.Add(btnTestConnection);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnTestConnection;
        private Button btnAddAsset;
        private TextBox txtAssetName;
        private Label label1;
        private TextBox txtNotes;
        private DateTimePicker dtpPurchaseDate;
        private Label label2;
    }
}
