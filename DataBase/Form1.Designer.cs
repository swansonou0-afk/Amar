
namespace SQLite
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageDictionary;
        private System.Windows.Forms.TabPage tabPageSaved;

        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbLang;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridView dataGridView2;

        private System.Windows.Forms.TextBox txtEng;
        private System.Windows.Forms.TextBox txtMon;
        private System.Windows.Forms.TextBox txtRus;

        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblEng;
        private System.Windows.Forms.Label lblMon;
        private System.Windows.Forms.Label lblRus;

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components =
                new System.ComponentModel.Container();

            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.aboutToolStripMenuItem =
                new System.Windows.Forms.ToolStripMenuItem();

            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageDictionary = new System.Windows.Forms.TabPage();
            this.tabPageSaved = new System.Windows.Forms.TabPage();

            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbLang = new System.Windows.Forms.ComboBox();

            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();

            this.txtEng = new System.Windows.Forms.TextBox();
            this.txtMon = new System.Windows.Forms.TextBox();
            this.txtRus = new System.Windows.Forms.TextBox();

            this.lblCount = new System.Windows.Forms.Label();
            this.lblEng = new System.Windows.Forms.Label();
            this.lblMon = new System.Windows.Forms.Label();
            this.lblRus = new System.Windows.Forms.Label();

            this.btnSave = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            this.menuStrip1.SuspendLayout();
            this.tabControl1.SuspendLayout();

            this.tabPageDictionary.SuspendLayout();
            this.tabPageSaved.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)
                (this.dataGridView1)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)
                (this.dataGridView2)).BeginInit();

            this.SuspendLayout();

            this.AutoScaleDimensions =
                new System.Drawing.SizeF(8F, 16F);

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.ClientSize =
                new System.Drawing.Size(900, 650);

            this.MinimumSize =
                new System.Drawing.Size(750, 550);

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Text = "My Dictionary";
            this.BackColor =
                System.Drawing.Color.WhiteSmoke;

            this.Load += new System.EventHandler(this.Form_Load);

            this.menuStrip1.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    this.aboutToolStripMenuItem
                });

            this.menuStrip1.Location =
                new System.Drawing.Point(0, 0);

            this.menuStrip1.Name = "menuStrip1";

            this.menuStrip1.Size =
                new System.Drawing.Size(900, 28);

            this.aboutToolStripMenuItem.Text = "About";

            this.aboutToolStripMenuItem.Click +=
                new System.EventHandler(
                    this.aboutToolStripMenuItem_Click);

            this.tabControl1.Controls.Add(
                this.tabPageDictionary);

            this.tabControl1.Controls.Add(
                this.tabPageSaved);

            this.tabControl1.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.tabControl1.Location =
                new System.Drawing.Point(0, 28);

            this.tabControl1.Name = "tabControl1";

            this.tabControl1.Padding =
                new System.Drawing.Point(15, 5);

           

            this.tabPageDictionary.Text = "Dictionary";
            this.tabPageDictionary.Name = "tabPageDictionary";

            this.tabPageDictionary.BackColor =
                System.Drawing.Color.WhiteSmoke;

            this.txtSearch.Location =
                new System.Drawing.Point(20, 20);

            this.txtSearch.Size =
                new System.Drawing.Size(480, 27);

            this.txtSearch.Font =
                new System.Drawing.Font("Segoe UI", 10F);

            this.txtSearch.PlaceholderText = "Search words...";

            this.txtSearch.TextChanged +=
                new System.EventHandler(
                    this.txtSearch_TextChanged);

            this.cmbLang.Location =
                new System.Drawing.Point(520, 20);

            this.cmbLang.Size =
                new System.Drawing.Size(180, 28);

            this.cmbLang.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cmbLang.SelectedIndexChanged +=
                new System.EventHandler(
                    this.cmbLang_SelectedIndexChanged);

            this.lblCount.Location =
                new System.Drawing.Point(720, 23);

            this.lblCount.Size =
                new System.Drawing.Size(150, 25);

            this.lblCount.Text = "Нийт: 0 үг";

            this.lblCount.Font =
                new System.Drawing.Font("Segoe UI", 9F);

            this.dataGridView1.Location =
                new System.Drawing.Point(20, 65);

            this.dataGridView1.Size =
                new System.Drawing.Size(840, 300);

            this.dataGridView1.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            this.dataGridView1.ReadOnly = true;

            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;

            this.dataGridView1.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.dataGridView1.MultiSelect = false;

            this.dataGridView1.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.dataGridView1.BackgroundColor =
                System.Drawing.Color.White;

            this.dataGridView1.SelectionChanged +=
                new System.EventHandler(
                    this.dataGridView1_SelectionChanged);


            this.lblEng.Text = "English";
            this.lblEng.Location =
                new System.Drawing.Point(20, 390);

            this.lblEng.Size =
                new System.Drawing.Size(250, 25);

            this.lblMon.Text = "Монгол";
            this.lblMon.Location =
                new System.Drawing.Point(310, 390);

            this.lblMon.Size =
                new System.Drawing.Size(250, 25);

            this.lblRus.Text = "Русский";
            this.lblRus.Location =
                new System.Drawing.Point(600, 390);

            this.lblRus.Size =
                new System.Drawing.Size(250, 25);


            this.txtEng.Location =
                new System.Drawing.Point(20, 420);

            this.txtEng.Size =
                new System.Drawing.Size(250, 30);

            this.txtMon.Location =
                new System.Drawing.Point(310, 420);

            this.txtMon.Size =
                new System.Drawing.Size(250, 30);

            this.txtRus.Location =
                new System.Drawing.Point(600, 420);

            this.txtRus.Size =
                new System.Drawing.Size(250, 30);


            this.btnSave.Text = "Save";
            this.btnSave.Location =
                new System.Drawing.Point(20, 490);

            this.btnSave.Size =
                new System.Drawing.Size(150, 45);

            this.btnSave.BackColor =
                System.Drawing.Color.LightBlue;

            this.btnSave.Click +=
                new System.EventHandler(this.btnSave_Click);

            this.btnAdd.Text = "Add";
            this.btnAdd.Location =
                new System.Drawing.Point(195, 490);

            this.btnAdd.Size =
                new System.Drawing.Size(150, 45);

            this.btnAdd.BackColor =
                System.Drawing.Color.LightGreen;

            this.btnAdd.Click +=
                new System.EventHandler(this.btnAdd_Click);

            this.btnUpdate.Text = "Update";
            this.btnUpdate.Location =
                new System.Drawing.Point(370, 490);

            this.btnUpdate.Size =
                new System.Drawing.Size(150, 45);

            this.btnUpdate.Click +=
                new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.Text = "Delete";
            this.btnDelete.Location =
                new System.Drawing.Point(545, 490);

            this.btnDelete.Size =
                new System.Drawing.Size(150, 45);

            this.btnDelete.BackColor =
                System.Drawing.Color.LightCoral;

            this.btnDelete.Click +=
                new System.EventHandler(this.btnDelete_Click);

            this.btnClear.Text = "Clear";
            this.btnClear.Location =
                new System.Drawing.Point(720, 490);

            this.btnClear.Size =
                new System.Drawing.Size(140, 45);

            this.btnClear.Click +=
                new System.EventHandler(this.btnClear_Click);

            this.tabPageDictionary.Controls.Add(this.txtSearch);
            this.tabPageDictionary.Controls.Add(this.cmbLang);
            this.tabPageDictionary.Controls.Add(this.lblCount);

            this.tabPageDictionary.Controls.Add(this.dataGridView1);

            this.tabPageDictionary.Controls.Add(this.lblEng);
            this.tabPageDictionary.Controls.Add(this.lblMon);
            this.tabPageDictionary.Controls.Add(this.lblRus);

            this.tabPageDictionary.Controls.Add(this.txtEng);
            this.tabPageDictionary.Controls.Add(this.txtMon);
            this.tabPageDictionary.Controls.Add(this.txtRus);

            this.tabPageDictionary.Controls.Add(this.btnSave);
            this.tabPageDictionary.Controls.Add(this.btnAdd);
            this.tabPageDictionary.Controls.Add(this.btnUpdate);
            this.tabPageDictionary.Controls.Add(this.btnDelete);
            this.tabPageDictionary.Controls.Add(this.btnClear);


            this.tabPageSaved.Text = "Saved Words";
            this.tabPageSaved.Name = "tabPageSaved";

            this.tabPageSaved.BackColor =
                System.Drawing.Color.WhiteSmoke;

            this.dataGridView2.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.dataGridView2.ReadOnly = true;

            this.dataGridView2.AllowUserToAddRows = false;
            this.dataGridView2.AllowUserToDeleteRows = false;

            this.dataGridView2.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.dataGridView2.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.dataGridView2.BackgroundColor =
                System.Drawing.Color.White;

            this.tabPageSaved.Controls.Add(this.dataGridView2);


            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.menuStrip1);

            this.MainMenuStrip = this.menuStrip1;


            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();

            this.tabControl1.ResumeLayout(false);

            this.tabPageDictionary.ResumeLayout(false);
            this.tabPageDictionary.PerformLayout();

            this.tabPageSaved.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)
                (this.dataGridView1)).EndInit();

            ((System.ComponentModel.ISupportInitialize)
                (this.dataGridView2)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
