namespace OrderTracker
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            tabMain = new TabControl();
            tabDashboard = new TabPage();
            tlpDashboard = new TableLayoutPanel();
            tlpRecentOrders = new TableLayoutPanel();
            label37 = new Label();
            dgvRecentOrders = new DataGridView();
            colOrderNumber = new DataGridViewTextBoxColumn();
            colUrgency = new DataGridViewTextBoxColumn();
            colSchoolName = new DataGridViewTextBoxColumn();
            colOrderDate = new DataGridViewTextBoxColumn();
            colOrderStatus = new DataGridViewTextBoxColumn();
            colID = new DataGridViewTextBoxColumn();
            cmsOrderActions = new ContextMenuStrip(components);
            tsmiDeleteOrder = new ToolStripMenuItem();
            tlpCards = new TableLayoutPanel();
            pnlTotalOrders = new Panel();
            label2 = new Label();
            lblTotalOrdersValue = new Label();
            label1 = new Label();
            pnlActiveOrders = new Panel();
            label4 = new Label();
            lblActiveOrdersValue = new Label();
            label3 = new Label();
            pnlCompletedOrders = new Panel();
            label6 = new Label();
            lblCompletedOrdersValue = new Label();
            label5 = new Label();
            pnlPendingItems = new Panel();
            label8 = new Label();
            lblPendingItemsValue = new Label();
            label7 = new Label();
            tlpSearch = new TableLayoutPanel();
            panel2 = new Panel();
            btnReset = new Button();
            cmbStatusOrder = new ComboBox();
            label38 = new Label();
            txtCari = new TextBox();
            label9 = new Label();
            tabOrder = new TabPage();
            tlpOrderLayout = new TableLayoutPanel();
            pnlOrderHeader = new Panel();
            btnPrint = new Button();
            btnAddNotes = new Button();
            txtNotes = new TextBox();
            label36 = new Label();
            dtpOrderDate = new DateTimePicker();
            btnCancel = new Button();
            btnSave = new Button();
            txtPIC = new TextBox();
            label15 = new Label();
            label14 = new Label();
            txtPhone = new TextBox();
            label13 = new Label();
            txtTeacherName = new TextBox();
            label12 = new Label();
            txtSchoolName = new TextBox();
            label11 = new Label();
            txtOrderNumber = new TextBox();
            label10 = new Label();
            splitOrderContent = new SplitContainer();
            tabOrderItems = new TabControl();
            tabProses = new TabPage();
            dgvOrderItems = new DataGridView();
            colItemName = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colUnitPrice = new DataGridViewTextBoxColumn();
            colReceived = new DataGridViewTextBoxColumn();
            colRemaining = new DataGridViewTextBoxColumn();
            colDescription = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            tabBeres = new TabPage();
            dgvBeres = new DataGridView();
            tlpActivityLog = new TableLayoutPanel();
            label16 = new Label();
            dgvActivityLog = new DataGridView();
            colActivityTime = new DataGridViewTextBoxColumn();
            colActivityDescription = new DataGridViewTextBoxColumn();
            tabDatabase = new TabPage();
            tlpDatabaseLayout = new TableLayoutPanel();
            panel1 = new Panel();
            label27 = new Label();
            lblLastBackupSIze = new Label();
            lblLastBackupLocation = new Label();
            lblLastBackupDate = new Label();
            label31 = new Label();
            label32 = new Label();
            label33 = new Label();
            label34 = new Label();
            label35 = new Label();
            tlpBackupRestore = new TableLayoutPanel();
            pnlRestore = new Panel();
            label25 = new Label();
            btnRestore = new Button();
            label26 = new Label();
            pnlBackup = new Panel();
            label23 = new Label();
            btnBackup = new Button();
            label22 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel3 = new Panel();
            btnSwitchDatabase = new Button();
            cmbDatabaseMode = new ComboBox();
            lblActiveDatabase = new Label();
            label39 = new Label();
            label42 = new Label();
            label43 = new Label();
            pnlDatabaseInfo = new Panel();
            lblDatabaseStatusValue = new Label();
            lblDatabasePath = new Label();
            lblDatabaseTypeValue = new Label();
            lblDatabaseNameValue = new Label();
            label21 = new Label();
            label20 = new Label();
            label19 = new Label();
            label18 = new Label();
            label17 = new Label();
            tabMain.SuspendLayout();
            tabDashboard.SuspendLayout();
            tlpDashboard.SuspendLayout();
            tlpRecentOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentOrders).BeginInit();
            cmsOrderActions.SuspendLayout();
            tlpCards.SuspendLayout();
            pnlTotalOrders.SuspendLayout();
            pnlActiveOrders.SuspendLayout();
            pnlCompletedOrders.SuspendLayout();
            pnlPendingItems.SuspendLayout();
            tlpSearch.SuspendLayout();
            panel2.SuspendLayout();
            tabOrder.SuspendLayout();
            tlpOrderLayout.SuspendLayout();
            pnlOrderHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitOrderContent).BeginInit();
            splitOrderContent.Panel1.SuspendLayout();
            splitOrderContent.Panel2.SuspendLayout();
            splitOrderContent.SuspendLayout();
            tabOrderItems.SuspendLayout();
            tabProses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).BeginInit();
            tabBeres.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBeres).BeginInit();
            tlpActivityLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvActivityLog).BeginInit();
            tabDatabase.SuspendLayout();
            tlpDatabaseLayout.SuspendLayout();
            panel1.SuspendLayout();
            tlpBackupRestore.SuspendLayout();
            pnlRestore.SuspendLayout();
            pnlBackup.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel3.SuspendLayout();
            pnlDatabaseInfo.SuspendLayout();
            SuspendLayout();
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabDashboard);
            tabMain.Controls.Add(tabOrder);
            tabMain.Controls.Add(tabDatabase);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Location = new Point(0, 0);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(878, 577);
            tabMain.TabIndex = 0;
            // 
            // tabDashboard
            // 
            tabDashboard.Controls.Add(tlpDashboard);
            tabDashboard.Location = new Point(4, 24);
            tabDashboard.Name = "tabDashboard";
            tabDashboard.Padding = new Padding(3);
            tabDashboard.Size = new Size(870, 549);
            tabDashboard.TabIndex = 0;
            tabDashboard.Text = "Dashboard";
            tabDashboard.UseVisualStyleBackColor = true;
            // 
            // tlpDashboard
            // 
            tlpDashboard.ColumnCount = 1;
            tlpDashboard.ColumnStyles.Add(new ColumnStyle());
            tlpDashboard.Controls.Add(tlpRecentOrders, 0, 2);
            tlpDashboard.Controls.Add(tlpCards, 0, 0);
            tlpDashboard.Controls.Add(tlpSearch, 0, 1);
            tlpDashboard.Dock = DockStyle.Fill;
            tlpDashboard.Location = new Point(3, 3);
            tlpDashboard.Name = "tlpDashboard";
            tlpDashboard.Padding = new Padding(15);
            tlpDashboard.RowCount = 3;
            tlpDashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            tlpDashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tlpDashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            tlpDashboard.Size = new Size(864, 543);
            tlpDashboard.TabIndex = 0;
            // 
            // tlpRecentOrders
            // 
            tlpRecentOrders.ColumnCount = 1;
            tlpRecentOrders.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRecentOrders.Controls.Add(label37, 0, 0);
            tlpRecentOrders.Controls.Add(dgvRecentOrders, 0, 1);
            tlpRecentOrders.Dock = DockStyle.Fill;
            tlpRecentOrders.Location = new Point(18, 222);
            tlpRecentOrders.Name = "tlpRecentOrders";
            tlpRecentOrders.Padding = new Padding(5);
            tlpRecentOrders.RowCount = 2;
            tlpRecentOrders.RowStyles.Add(new RowStyle());
            tlpRecentOrders.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRecentOrders.Size = new Size(834, 303);
            tlpRecentOrders.TabIndex = 2;
            // 
            // label37
            // 
            label37.AutoSize = true;
            label37.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label37.Location = new Point(8, 5);
            label37.Name = "label37";
            label37.Size = new Size(115, 21);
            label37.TabIndex = 0;
            label37.Text = "Order Terbaru";
            // 
            // dgvRecentOrders
            // 
            dgvRecentOrders.AllowUserToAddRows = false;
            dgvRecentOrders.AllowUserToDeleteRows = false;
            dgvRecentOrders.AllowUserToResizeRows = false;
            dgvRecentOrders.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvRecentOrders.BackgroundColor = Color.White;
            dgvRecentOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecentOrders.Columns.AddRange(new DataGridViewColumn[] { colOrderNumber, colUrgency, colSchoolName, colOrderDate, colOrderStatus, colID });
            dgvRecentOrders.ContextMenuStrip = cmsOrderActions;
            dgvRecentOrders.Dock = DockStyle.Fill;
            dgvRecentOrders.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvRecentOrders.GridColor = Color.Gainsboro;
            dgvRecentOrders.Location = new Point(8, 29);
            dgvRecentOrders.MultiSelect = false;
            dgvRecentOrders.Name = "dgvRecentOrders";
            dgvRecentOrders.ReadOnly = true;
            dgvRecentOrders.RowHeadersVisible = false;
            dgvRecentOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentOrders.Size = new Size(818, 266);
            dgvRecentOrders.TabIndex = 1;
            dgvRecentOrders.CellDoubleClick += dgvRecentOrders_CellDoubleClick;
            dgvRecentOrders.CellFormatting += dgvRecentOrders_CellFormatting;
            // 
            // colOrderNumber
            // 
            colOrderNumber.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            colOrderNumber.DefaultCellStyle = dataGridViewCellStyle1;
            colOrderNumber.FillWeight = 19.6954327F;
            colOrderNumber.HeaderText = "No. Order";
            colOrderNumber.Name = "colOrderNumber";
            colOrderNumber.ReadOnly = true;
            // 
            // colUrgency
            // 
            colUrgency.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            colUrgency.DefaultCellStyle = dataGridViewCellStyle2;
            colUrgency.FillWeight = 101.522842F;
            colUrgency.HeaderText = "Urgency";
            colUrgency.Name = "colUrgency";
            colUrgency.ReadOnly = true;
            colUrgency.Width = 120;
            // 
            // colSchoolName
            // 
            colSchoolName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colSchoolName.FillWeight = 34.4670029F;
            colSchoolName.HeaderText = "Nama Sekolah";
            colSchoolName.Name = "colSchoolName";
            colSchoolName.ReadOnly = true;
            // 
            // colOrderDate
            // 
            colOrderDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle3.Format = "dd/MMM/yyyy";
            colOrderDate.DefaultCellStyle = dataGridViewCellStyle3;
            colOrderDate.FillWeight = 24.6192913F;
            colOrderDate.HeaderText = "Tanggal Order";
            colOrderDate.Name = "colOrderDate";
            colOrderDate.ReadOnly = true;
            // 
            // colOrderStatus
            // 
            colOrderStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colOrderStatus.FillWeight = 19.6954327F;
            colOrderStatus.HeaderText = "Status";
            colOrderStatus.Name = "colOrderStatus";
            colOrderStatus.ReadOnly = true;
            // 
            // colID
            // 
            colID.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colID.DataPropertyName = "Id";
            colID.HeaderText = "Order ID";
            colID.Name = "colID";
            colID.ReadOnly = true;
            colID.Visible = false;
            // 
            // cmsOrderActions
            // 
            cmsOrderActions.Items.AddRange(new ToolStripItem[] { tsmiDeleteOrder });
            cmsOrderActions.Name = "cmsOrderActions";
            cmsOrderActions.Size = new Size(142, 26);
            // 
            // tsmiDeleteOrder
            // 
            tsmiDeleteOrder.Name = "tsmiDeleteOrder";
            tsmiDeleteOrder.Size = new Size(141, 22);
            tsmiDeleteOrder.Text = "Hapus Order";
            tsmiDeleteOrder.Click += tsmiDeleteOrder_Click;
            // 
            // tlpCards
            // 
            tlpCards.ColumnCount = 4;
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.Controls.Add(pnlTotalOrders, 0, 0);
            tlpCards.Controls.Add(pnlActiveOrders, 1, 0);
            tlpCards.Controls.Add(pnlCompletedOrders, 2, 0);
            tlpCards.Controls.Add(pnlPendingItems, 3, 0);
            tlpCards.Dock = DockStyle.Fill;
            tlpCards.Location = new Point(18, 18);
            tlpCards.Name = "tlpCards";
            tlpCards.Padding = new Padding(5);
            tlpCards.RowCount = 1;
            tlpCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCards.Size = new Size(834, 147);
            tlpCards.TabIndex = 0;
            // 
            // pnlTotalOrders
            // 
            pnlTotalOrders.BackColor = Color.White;
            pnlTotalOrders.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalOrders.Controls.Add(label2);
            pnlTotalOrders.Controls.Add(lblTotalOrdersValue);
            pnlTotalOrders.Controls.Add(label1);
            pnlTotalOrders.Dock = DockStyle.Fill;
            pnlTotalOrders.Location = new Point(13, 13);
            pnlTotalOrders.Margin = new Padding(8);
            pnlTotalOrders.Name = "pnlTotalOrders";
            pnlTotalOrders.Size = new Size(190, 121);
            pnlTotalOrders.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 100);
            label2.Name = "label2";
            label2.Size = new Size(80, 15);
            label2.TabIndex = 3;
            label2.Text = "Seluruh Order";
            // 
            // lblTotalOrdersValue
            // 
            lblTotalOrdersValue.AutoSize = true;
            lblTotalOrdersValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalOrdersValue.ForeColor = Color.RoyalBlue;
            lblTotalOrdersValue.Location = new Point(17, 43);
            lblTotalOrdersValue.Name = "lblTotalOrdersValue";
            lblTotalOrdersValue.Size = new Size(74, 45);
            lblTotalOrdersValue.TabIndex = 2;
            lblTotalOrdersValue.Text = "120";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(15, 11);
            label1.Name = "label1";
            label1.Size = new Size(78, 17);
            label1.TabIndex = 1;
            label1.Text = "Total Order";
            // 
            // pnlActiveOrders
            // 
            pnlActiveOrders.BackColor = Color.White;
            pnlActiveOrders.BorderStyle = BorderStyle.FixedSingle;
            pnlActiveOrders.Controls.Add(label4);
            pnlActiveOrders.Controls.Add(lblActiveOrdersValue);
            pnlActiveOrders.Controls.Add(label3);
            pnlActiveOrders.Dock = DockStyle.Fill;
            pnlActiveOrders.Location = new Point(219, 13);
            pnlActiveOrders.Margin = new Padding(8);
            pnlActiveOrders.Name = "pnlActiveOrders";
            pnlActiveOrders.Size = new Size(190, 121);
            pnlActiveOrders.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 100);
            label4.Name = "label4";
            label4.Size = new Size(112, 15);
            label4.TabIndex = 5;
            label4.Text = "Masih dalam proses";
            // 
            // lblActiveOrdersValue
            // 
            lblActiveOrdersValue.AutoSize = true;
            lblActiveOrdersValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblActiveOrdersValue.ForeColor = Color.LightSalmon;
            lblActiveOrdersValue.Location = new Point(16, 43);
            lblActiveOrdersValue.Name = "lblActiveOrdersValue";
            lblActiveOrdersValue.Size = new Size(56, 45);
            lblActiveOrdersValue.TabIndex = 4;
            lblActiveOrdersValue.Text = "35";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(16, 15);
            label3.Name = "label3";
            label3.Size = new Size(77, 17);
            label3.TabIndex = 3;
            label3.Text = "Order Aktif";
            // 
            // pnlCompletedOrders
            // 
            pnlCompletedOrders.BackColor = Color.White;
            pnlCompletedOrders.BorderStyle = BorderStyle.FixedSingle;
            pnlCompletedOrders.Controls.Add(label6);
            pnlCompletedOrders.Controls.Add(lblCompletedOrdersValue);
            pnlCompletedOrders.Controls.Add(label5);
            pnlCompletedOrders.Dock = DockStyle.Fill;
            pnlCompletedOrders.Location = new Point(425, 13);
            pnlCompletedOrders.Margin = new Padding(8);
            pnlCompletedOrders.Name = "pnlCompletedOrders";
            pnlCompletedOrders.Size = new Size(190, 121);
            pnlCompletedOrders.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(16, 100);
            label6.Name = "label6";
            label6.Size = new Size(77, 15);
            label6.TabIndex = 7;
            label6.Text = "Sudah selesai";
            // 
            // lblCompletedOrdersValue
            // 
            lblCompletedOrdersValue.AutoSize = true;
            lblCompletedOrdersValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCompletedOrdersValue.ForeColor = Color.SeaGreen;
            lblCompletedOrdersValue.Location = new Point(16, 43);
            lblCompletedOrdersValue.Name = "lblCompletedOrdersValue";
            lblCompletedOrdersValue.Size = new Size(56, 45);
            lblCompletedOrdersValue.TabIndex = 6;
            lblCompletedOrdersValue.Text = "80";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(16, 15);
            label5.Name = "label5";
            label5.Size = new Size(85, 17);
            label5.TabIndex = 5;
            label5.Text = "Total Selesai";
            // 
            // pnlPendingItems
            // 
            pnlPendingItems.BackColor = Color.White;
            pnlPendingItems.BorderStyle = BorderStyle.FixedSingle;
            pnlPendingItems.Controls.Add(label8);
            pnlPendingItems.Controls.Add(lblPendingItemsValue);
            pnlPendingItems.Controls.Add(label7);
            pnlPendingItems.Dock = DockStyle.Fill;
            pnlPendingItems.Location = new Point(631, 13);
            pnlPendingItems.Margin = new Padding(8);
            pnlPendingItems.Name = "pnlPendingItems";
            pnlPendingItems.Size = new Size(190, 121);
            pnlPendingItems.TabIndex = 3;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(18, 100);
            label8.Name = "label8";
            label8.Size = new Size(120, 15);
            label8.TabIndex = 8;
            label8.Text = "Masih Harus diterima";
            // 
            // lblPendingItemsValue
            // 
            lblPendingItemsValue.AutoSize = true;
            lblPendingItemsValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPendingItemsValue.ForeColor = Color.SteelBlue;
            lblPendingItemsValue.Location = new Point(17, 43);
            lblPendingItemsValue.Name = "lblPendingItemsValue";
            lblPendingItemsValue.Size = new Size(74, 45);
            lblPendingItemsValue.TabIndex = 6;
            lblPendingItemsValue.Text = "245";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(17, 15);
            label7.Name = "label7";
            label7.Size = new Size(125, 17);
            label7.TabIndex = 5;
            label7.Text = "Item Belum Selesai";
            // 
            // tlpSearch
            // 
            tlpSearch.ColumnCount = 1;
            tlpSearch.ColumnStyles.Add(new ColumnStyle());
            tlpSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tlpSearch.Controls.Add(panel2, 0, 0);
            tlpSearch.Dock = DockStyle.Fill;
            tlpSearch.Location = new Point(18, 171);
            tlpSearch.Name = "tlpSearch";
            tlpSearch.Padding = new Padding(3);
            tlpSearch.RowCount = 1;
            tlpSearch.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSearch.Size = new Size(834, 45);
            tlpSearch.TabIndex = 1;
            tlpSearch.Paint += tlpSearch_Paint;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnReset);
            panel2.Controls.Add(cmbStatusOrder);
            panel2.Controls.Add(label38);
            panel2.Controls.Add(txtCari);
            panel2.Controls.Add(label9);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(6, 6);
            panel2.Name = "panel2";
            panel2.Size = new Size(822, 33);
            panel2.TabIndex = 2;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.DimGray;
            btnReset.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReset.ForeColor = SystemColors.Control;
            btnReset.Location = new Point(667, 7);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 23);
            btnReset.TabIndex = 4;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // cmbStatusOrder
            // 
            cmbStatusOrder.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusOrder.FormattingEnabled = true;
            cmbStatusOrder.Items.AddRange(new object[] { "Semua Status", "Aktif", "Selesai" });
            cmbStatusOrder.Location = new Point(427, 7);
            cmbStatusOrder.Name = "cmbStatusOrder";
            cmbStatusOrder.Size = new Size(144, 23);
            cmbStatusOrder.TabIndex = 3;
            cmbStatusOrder.SelectedIndexChanged += cmbStatusOrder_SelectedIndexChanged;
            // 
            // label38
            // 
            label38.AutoSize = true;
            label38.Location = new Point(348, 12);
            label38.Name = "label38";
            label38.Size = new Size(71, 15);
            label38.TabIndex = 2;
            label38.Text = "Filter Status:";
            // 
            // txtCari
            // 
            txtCari.Location = new Point(137, 7);
            txtCari.Name = "txtCari";
            txtCari.Size = new Size(205, 23);
            txtCari.TabIndex = 1;
            txtCari.TextChanged += txtCari_TextChanged_1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(11, 11);
            label9.Name = "label9";
            label9.Size = new Size(110, 15);
            label9.TabIndex = 0;
            label9.Text = "Cari Sekolah / Item:";
            // 
            // tabOrder
            // 
            tabOrder.Controls.Add(tlpOrderLayout);
            tabOrder.Location = new Point(4, 24);
            tabOrder.Name = "tabOrder";
            tabOrder.Padding = new Padding(3);
            tabOrder.Size = new Size(870, 549);
            tabOrder.TabIndex = 1;
            tabOrder.Text = "Order";
            tabOrder.UseVisualStyleBackColor = true;
            // 
            // tlpOrderLayout
            // 
            tlpOrderLayout.ColumnCount = 1;
            tlpOrderLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpOrderLayout.Controls.Add(pnlOrderHeader, 0, 0);
            tlpOrderLayout.Controls.Add(splitOrderContent, 0, 1);
            tlpOrderLayout.Dock = DockStyle.Fill;
            tlpOrderLayout.Location = new Point(3, 3);
            tlpOrderLayout.Name = "tlpOrderLayout";
            tlpOrderLayout.RowCount = 2;
            tlpOrderLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpOrderLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 75F));
            tlpOrderLayout.Size = new Size(864, 543);
            tlpOrderLayout.TabIndex = 0;
            // 
            // pnlOrderHeader
            // 
            pnlOrderHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlOrderHeader.Controls.Add(btnPrint);
            pnlOrderHeader.Controls.Add(btnAddNotes);
            pnlOrderHeader.Controls.Add(txtNotes);
            pnlOrderHeader.Controls.Add(label36);
            pnlOrderHeader.Controls.Add(dtpOrderDate);
            pnlOrderHeader.Controls.Add(btnCancel);
            pnlOrderHeader.Controls.Add(btnSave);
            pnlOrderHeader.Controls.Add(txtPIC);
            pnlOrderHeader.Controls.Add(label15);
            pnlOrderHeader.Controls.Add(label14);
            pnlOrderHeader.Controls.Add(txtPhone);
            pnlOrderHeader.Controls.Add(label13);
            pnlOrderHeader.Controls.Add(txtTeacherName);
            pnlOrderHeader.Controls.Add(label12);
            pnlOrderHeader.Controls.Add(txtSchoolName);
            pnlOrderHeader.Controls.Add(label11);
            pnlOrderHeader.Controls.Add(txtOrderNumber);
            pnlOrderHeader.Controls.Add(label10);
            pnlOrderHeader.Dock = DockStyle.Fill;
            pnlOrderHeader.Location = new Point(5, 5);
            pnlOrderHeader.Margin = new Padding(5);
            pnlOrderHeader.Name = "pnlOrderHeader";
            pnlOrderHeader.Padding = new Padding(10);
            pnlOrderHeader.Size = new Size(854, 125);
            pnlOrderHeader.TabIndex = 0;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.LightSkyBlue;
            btnPrint.Location = new Point(761, 95);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(75, 23);
            btnPrint.TabIndex = 18;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnAddNotes
            // 
            btnAddNotes.BackColor = Color.GhostWhite;
            btnAddNotes.Location = new Point(764, 64);
            btnAddNotes.Name = "btnAddNotes";
            btnAddNotes.Size = new Size(75, 23);
            btnAddNotes.TabIndex = 17;
            btnAddNotes.Text = "+ Notes";
            btnAddNotes.UseVisualStyleBackColor = false;
            btnAddNotes.Click += btnAddNotes_Click;
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(589, 64);
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(169, 23);
            txtNotes.TabIndex = 16;
            // 
            // label36
            // 
            label36.AutoSize = true;
            label36.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label36.Location = new Point(467, 67);
            label36.Name = "label36";
            label36.Size = new Size(43, 15);
            label36.TabIndex = 15;
            label36.Text = "Notes:";
            // 
            // dtpOrderDate
            // 
            dtpOrderDate.Location = new Point(589, 5);
            dtpOrderDate.Name = "dtpOrderDate";
            dtpOrderDate.Size = new Size(250, 23);
            dtpOrderDate.TabIndex = 14;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.RosyBrown;
            btnCancel.Location = new Point(599, 95);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "Tutup";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.GreenYellow;
            btnSave.Location = new Point(680, 95);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 12;
            btnSave.Text = "Simpan";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtPIC
            // 
            txtPIC.BackColor = Color.Yellow;
            txtPIC.Location = new Point(589, 35);
            txtPIC.Name = "txtPIC";
            txtPIC.Size = new Size(250, 23);
            txtPIC.TabIndex = 11;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(467, 38);
            label15.Name = "label15";
            label15.Size = new Size(28, 15);
            label15.TabIndex = 10;
            label15.Text = "PIC:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(467, 9);
            label14.Name = "label14";
            label14.Size = new Size(88, 15);
            label14.TabIndex = 8;
            label14.Text = "Tanggal Order:";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(135, 93);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(250, 23);
            txtPhone.TabIndex = 7;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(13, 96);
            label13.Name = "label13";
            label13.Size = new Size(72, 15);
            label13.TabIndex = 6;
            label13.Text = "Nomor WA:";
            // 
            // txtTeacherName
            // 
            txtTeacherName.Location = new Point(135, 64);
            txtTeacherName.Name = "txtTeacherName";
            txtTeacherName.Size = new Size(250, 23);
            txtTeacherName.TabIndex = 5;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(13, 67);
            label12.Name = "label12";
            label12.Size = new Size(73, 15);
            label12.TabIndex = 4;
            label12.Text = "Nama Guru:";
            // 
            // txtSchoolName
            // 
            txtSchoolName.BackColor = Color.Yellow;
            txtSchoolName.Location = new Point(135, 35);
            txtSchoolName.Name = "txtSchoolName";
            txtSchoolName.Size = new Size(250, 23);
            txtSchoolName.TabIndex = 3;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(13, 38);
            label11.Name = "label11";
            label11.Size = new Size(84, 15);
            label11.TabIndex = 2;
            label11.Text = "Nama Instansi";
            // 
            // txtOrderNumber
            // 
            txtOrderNumber.Location = new Point(135, 6);
            txtOrderNumber.Name = "txtOrderNumber";
            txtOrderNumber.ReadOnly = true;
            txtOrderNumber.Size = new Size(250, 23);
            txtOrderNumber.TabIndex = 1;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(13, 9);
            label10.Name = "label10";
            label10.Size = new Size(62, 15);
            label10.TabIndex = 0;
            label10.Text = "No Order:";
            // 
            // splitOrderContent
            // 
            splitOrderContent.Dock = DockStyle.Fill;
            splitOrderContent.Location = new Point(3, 138);
            splitOrderContent.Name = "splitOrderContent";
            // 
            // splitOrderContent.Panel1
            // 
            splitOrderContent.Panel1.Controls.Add(tabOrderItems);
            splitOrderContent.Panel1MinSize = 300;
            // 
            // splitOrderContent.Panel2
            // 
            splitOrderContent.Panel2.Controls.Add(tlpActivityLog);
            splitOrderContent.Panel2MinSize = 250;
            splitOrderContent.Size = new Size(858, 402);
            splitOrderContent.SplitterDistance = 600;
            splitOrderContent.SplitterWidth = 6;
            splitOrderContent.TabIndex = 1;
            // 
            // tabOrderItems
            // 
            tabOrderItems.Controls.Add(tabProses);
            tabOrderItems.Controls.Add(tabBeres);
            tabOrderItems.Dock = DockStyle.Fill;
            tabOrderItems.Location = new Point(0, 0);
            tabOrderItems.Name = "tabOrderItems";
            tabOrderItems.SelectedIndex = 0;
            tabOrderItems.Size = new Size(600, 402);
            tabOrderItems.TabIndex = 0;
            // 
            // tabProses
            // 
            tabProses.Controls.Add(dgvOrderItems);
            tabProses.Location = new Point(4, 24);
            tabProses.Name = "tabProses";
            tabProses.Padding = new Padding(3);
            tabProses.Size = new Size(592, 374);
            tabProses.TabIndex = 0;
            tabProses.Text = "Sedang Proses";
            tabProses.UseVisualStyleBackColor = true;
            // 
            // dgvOrderItems
            // 
            dgvOrderItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderItems.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvOrderItems.BackgroundColor = SystemColors.Control;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvOrderItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvOrderItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderItems.Columns.AddRange(new DataGridViewColumn[] { colItemName, colQuantity, colUnitPrice, colReceived, colRemaining, colDescription, colStatus });
            dgvOrderItems.Dock = DockStyle.Fill;
            dgvOrderItems.Location = new Point(3, 3);
            dgvOrderItems.MultiSelect = false;
            dgvOrderItems.Name = "dgvOrderItems";
            dgvOrderItems.RowTemplate.Height = 28;
            dgvOrderItems.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvOrderItems.Size = new Size(586, 368);
            dgvOrderItems.TabIndex = 0;
            dgvOrderItems.CellEndEdit += dgvOrderItems_CellEndEdit;
            dgvOrderItems.CellValueChanged += dgvOrderItems_CellValueChanged;
            dgvOrderItems.EditingControlShowing += dgvOrderItems_EditingControlShowing;
            dgvOrderItems.KeyDown += dgvOrderItems_KeyDown;
            // 
            // colItemName
            // 
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            colItemName.DefaultCellStyle = dataGridViewCellStyle5;
            colItemName.FillWeight = 87.05584F;
            colItemName.HeaderText = "Nama Barang";
            colItemName.Name = "colItemName";
            // 
            // colQuantity
            // 
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleRight;
            colQuantity.DefaultCellStyle = dataGridViewCellStyle6;
            colQuantity.FillWeight = 50F;
            colQuantity.HeaderText = "Qty";
            colQuantity.Name = "colQuantity";
            // 
            // colUnitPrice
            // 
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.Format = "N0";
            colUnitPrice.DefaultCellStyle = dataGridViewCellStyle7;
            colUnitPrice.FillWeight = 87.05584F;
            colUnitPrice.HeaderText = "Harga Satuan";
            colUnitPrice.Name = "colUnitPrice";
            // 
            // colReceived
            // 
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleRight;
            colReceived.DefaultCellStyle = dataGridViewCellStyle8;
            colReceived.FillWeight = 60F;
            colReceived.HeaderText = "Diterima";
            colReceived.Name = "colReceived";
            // 
            // colRemaining
            // 
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleRight;
            colRemaining.DefaultCellStyle = dataGridViewCellStyle9;
            colRemaining.FillWeight = 50F;
            colRemaining.HeaderText = "Sisa";
            colRemaining.Name = "colRemaining";
            colRemaining.ReadOnly = true;
            // 
            // colDescription
            // 
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.True;
            colDescription.DefaultCellStyle = dataGridViewCellStyle10;
            colDescription.FillWeight = 87.05584F;
            colDescription.HeaderText = "Deskripsi";
            colDescription.Name = "colDescription";
            // 
            // colStatus
            // 
            colStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colStatus.FillWeight = 87.05584F;
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // tabBeres
            // 
            tabBeres.Controls.Add(dgvBeres);
            tabBeres.Location = new Point(4, 24);
            tabBeres.Name = "tabBeres";
            tabBeres.Padding = new Padding(3);
            tabBeres.Size = new Size(592, 374);
            tabBeres.TabIndex = 1;
            tabBeres.Text = "Sudah Beres";
            tabBeres.UseVisualStyleBackColor = true;
            // 
            // dgvBeres
            // 
            dgvBeres.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBeres.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvBeres.BackgroundColor = SystemColors.Control;
            dgvBeres.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBeres.Dock = DockStyle.Fill;
            dgvBeres.Location = new Point(3, 3);
            dgvBeres.Name = "dgvBeres";
            dgvBeres.ReadOnly = true;
            dgvBeres.RowHeadersVisible = false;
            dgvBeres.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBeres.Size = new Size(586, 368);
            dgvBeres.TabIndex = 0;
            // 
            // tlpActivityLog
            // 
            tlpActivityLog.ColumnCount = 1;
            tlpActivityLog.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpActivityLog.Controls.Add(label16, 0, 0);
            tlpActivityLog.Controls.Add(dgvActivityLog, 0, 1);
            tlpActivityLog.Dock = DockStyle.Fill;
            tlpActivityLog.Location = new Point(0, 0);
            tlpActivityLog.Name = "tlpActivityLog";
            tlpActivityLog.Padding = new Padding(5);
            tlpActivityLog.RowCount = 2;
            tlpActivityLog.RowStyles.Add(new RowStyle());
            tlpActivityLog.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpActivityLog.Size = new Size(252, 402);
            tlpActivityLog.TabIndex = 0;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Dock = DockStyle.Top;
            label16.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(8, 5);
            label16.Name = "label16";
            label16.Size = new Size(236, 21);
            label16.TabIndex = 0;
            label16.Text = "Activity Log";
            // 
            // dgvActivityLog
            // 
            dgvActivityLog.AllowUserToAddRows = false;
            dgvActivityLog.AllowUserToDeleteRows = false;
            dgvActivityLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvActivityLog.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvActivityLog.BackgroundColor = SystemColors.Control;
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = SystemColors.Control;
            dataGridViewCellStyle11.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle11.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle11.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = DataGridViewTriState.True;
            dgvActivityLog.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            dgvActivityLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvActivityLog.Columns.AddRange(new DataGridViewColumn[] { colActivityTime, colActivityDescription });
            dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = SystemColors.Window;
            dataGridViewCellStyle13.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle13.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle13.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle13.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = DataGridViewTriState.True;
            dgvActivityLog.DefaultCellStyle = dataGridViewCellStyle13;
            dgvActivityLog.Dock = DockStyle.Fill;
            dgvActivityLog.GridColor = SystemColors.InactiveCaption;
            dgvActivityLog.Location = new Point(8, 29);
            dgvActivityLog.MultiSelect = false;
            dgvActivityLog.Name = "dgvActivityLog";
            dgvActivityLog.ReadOnly = true;
            dgvActivityLog.RowHeadersVisible = false;
            dgvActivityLog.RowTemplate.Height = 35;
            dgvActivityLog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActivityLog.Size = new Size(236, 365);
            dgvActivityLog.TabIndex = 1;
            // 
            // colActivityTime
            // 
            colActivityTime.FillWeight = 30F;
            colActivityTime.HeaderText = "Waktu";
            colActivityTime.Name = "colActivityTime";
            colActivityTime.ReadOnly = true;
            // 
            // colActivityDescription
            // 
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.True;
            colActivityDescription.DefaultCellStyle = dataGridViewCellStyle12;
            colActivityDescription.FillWeight = 70F;
            colActivityDescription.HeaderText = "Aktivitas";
            colActivityDescription.Name = "colActivityDescription";
            colActivityDescription.ReadOnly = true;
            // 
            // tabDatabase
            // 
            tabDatabase.Controls.Add(tlpDatabaseLayout);
            tabDatabase.Location = new Point(4, 24);
            tabDatabase.Name = "tabDatabase";
            tabDatabase.Size = new Size(870, 549);
            tabDatabase.TabIndex = 2;
            tabDatabase.Text = "Database";
            tabDatabase.UseVisualStyleBackColor = true;
            // 
            // tlpDatabaseLayout
            // 
            tlpDatabaseLayout.ColumnCount = 1;
            tlpDatabaseLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDatabaseLayout.Controls.Add(panel1, 0, 2);
            tlpDatabaseLayout.Controls.Add(tlpBackupRestore, 0, 1);
            tlpDatabaseLayout.Controls.Add(tableLayoutPanel1, 0, 0);
            tlpDatabaseLayout.Dock = DockStyle.Fill;
            tlpDatabaseLayout.Location = new Point(0, 0);
            tlpDatabaseLayout.Name = "tlpDatabaseLayout";
            tlpDatabaseLayout.Padding = new Padding(15);
            tlpDatabaseLayout.RowCount = 3;
            tlpDatabaseLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            tlpDatabaseLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            tlpDatabaseLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            tlpDatabaseLayout.Size = new Size(870, 549);
            tlpDatabaseLayout.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label27);
            panel1.Controls.Add(lblLastBackupSIze);
            panel1.Controls.Add(lblLastBackupLocation);
            panel1.Controls.Add(lblLastBackupDate);
            panel1.Controls.Add(label31);
            panel1.Controls.Add(label32);
            panel1.Controls.Add(label33);
            panel1.Controls.Add(label34);
            panel1.Controls.Add(label35);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(20, 382);
            panel1.Margin = new Padding(5);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(15);
            panel1.Size = new Size(830, 147);
            panel1.TabIndex = 2;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label27.Location = new Point(177, 152);
            label27.Name = "label27";
            label27.Size = new Size(64, 15);
            label27.TabIndex = 8;
            label27.Text = "Connected";
            // 
            // lblLastBackupSIze
            // 
            lblLastBackupSIze.AutoSize = true;
            lblLastBackupSIze.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLastBackupSIze.Location = new Point(162, 115);
            lblLastBackupSIze.Name = "lblLastBackupSIze";
            lblLastBackupSIze.Size = new Size(12, 15);
            lblLastBackupSIze.TabIndex = 7;
            lblLastBackupSIze.Text = "-";
            // 
            // lblLastBackupLocation
            // 
            lblLastBackupLocation.AutoSize = true;
            lblLastBackupLocation.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLastBackupLocation.Location = new Point(162, 86);
            lblLastBackupLocation.Name = "lblLastBackupLocation";
            lblLastBackupLocation.Size = new Size(12, 15);
            lblLastBackupLocation.TabIndex = 6;
            lblLastBackupLocation.Text = "-";
            // 
            // lblLastBackupDate
            // 
            lblLastBackupDate.AutoSize = true;
            lblLastBackupDate.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLastBackupDate.Location = new Point(162, 57);
            lblLastBackupDate.Name = "lblLastBackupDate";
            lblLastBackupDate.Size = new Size(105, 15);
            lblLastBackupDate.TabIndex = 5;
            lblLastBackupDate.Text = "Belum ada backup";
            // 
            // label31
            // 
            label31.AutoSize = true;
            label31.Location = new Point(33, 152);
            label31.Name = "label31";
            label31.Size = new Size(39, 15);
            label31.TabIndex = 4;
            label31.Text = "Status";
            // 
            // label32
            // 
            label32.AutoSize = true;
            label32.Location = new Point(18, 115);
            label32.Name = "label32";
            label32.Size = new Size(66, 15);
            label32.TabIndex = 3;
            label32.Text = "Ukuran File";
            // 
            // label33
            // 
            label33.AutoSize = true;
            label33.Location = new Point(18, 86);
            label33.Name = "label33";
            label33.Size = new Size(61, 15);
            label33.TabIndex = 2;
            label33.Text = "Lokasi File";
            // 
            // label34
            // 
            label34.AutoSize = true;
            label34.Location = new Point(18, 57);
            label34.Name = "label34";
            label34.Size = new Size(91, 15);
            label34.TabIndex = 1;
            label34.Text = "Tanggal Backup";
            // 
            // label35
            // 
            label35.AutoSize = true;
            label35.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label35.Location = new Point(15, 15);
            label35.Name = "label35";
            label35.Size = new Size(209, 21);
            label35.TabIndex = 0;
            label35.Text = "Informasi Backup Terakhir";
            // 
            // tlpBackupRestore
            // 
            tlpBackupRestore.ColumnCount = 2;
            tlpBackupRestore.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpBackupRestore.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpBackupRestore.Controls.Add(pnlRestore, 1, 0);
            tlpBackupRestore.Controls.Add(pnlBackup, 0, 0);
            tlpBackupRestore.Dock = DockStyle.Fill;
            tlpBackupRestore.Location = new Point(18, 199);
            tlpBackupRestore.Name = "tlpBackupRestore";
            tlpBackupRestore.RowCount = 1;
            tlpBackupRestore.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBackupRestore.Size = new Size(834, 175);
            tlpBackupRestore.TabIndex = 1;
            // 
            // pnlRestore
            // 
            pnlRestore.BorderStyle = BorderStyle.FixedSingle;
            pnlRestore.Controls.Add(label25);
            pnlRestore.Controls.Add(btnRestore);
            pnlRestore.Controls.Add(label26);
            pnlRestore.Dock = DockStyle.Fill;
            pnlRestore.Location = new Point(422, 5);
            pnlRestore.Margin = new Padding(5);
            pnlRestore.Name = "pnlRestore";
            pnlRestore.Size = new Size(407, 165);
            pnlRestore.TabIndex = 1;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Location = new Point(15, 106);
            label25.Name = "label25";
            label25.Size = new Size(190, 15);
            label25.TabIndex = 5;
            label25.Text = "Pulihkan database dari file backup.";
            // 
            // btnRestore
            // 
            btnRestore.Location = new Point(15, 59);
            btnRestore.Name = "btnRestore";
            btnRestore.Size = new Size(177, 30);
            btnRestore.TabIndex = 2;
            btnRestore.Text = "Restore Database";
            btnRestore.UseVisualStyleBackColor = true;
            btnRestore.Click += btnRestore_Click;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label26.Location = new Point(15, 16);
            label26.Name = "label26";
            label26.Size = new Size(142, 21);
            label26.TabIndex = 1;
            label26.Text = "Restore Database";
            // 
            // pnlBackup
            // 
            pnlBackup.BorderStyle = BorderStyle.FixedSingle;
            pnlBackup.Controls.Add(label23);
            pnlBackup.Controls.Add(btnBackup);
            pnlBackup.Controls.Add(label22);
            pnlBackup.Dock = DockStyle.Fill;
            pnlBackup.Location = new Point(5, 5);
            pnlBackup.Margin = new Padding(5);
            pnlBackup.Name = "pnlBackup";
            pnlBackup.Size = new Size(407, 165);
            pnlBackup.TabIndex = 0;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(15, 106);
            label23.Name = "label23";
            label23.Size = new Size(242, 15);
            label23.TabIndex = 5;
            label23.Text = "Buat salinan database untuk keamanan data.";
            // 
            // btnBackup
            // 
            btnBackup.Location = new Point(15, 59);
            btnBackup.Name = "btnBackup";
            btnBackup.Size = new Size(177, 30);
            btnBackup.TabIndex = 2;
            btnBackup.Text = "Backup Database";
            btnBackup.UseVisualStyleBackColor = true;
            btnBackup.Click += btnBackup_Click;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label22.Location = new Point(15, 16);
            label22.Name = "label22";
            label22.Size = new Size(141, 21);
            label22.TabIndex = 1;
            label22.Text = "Backup Database";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(panel3, 1, 0);
            tableLayoutPanel1.Controls.Add(pnlDatabaseInfo, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(20, 20);
            tableLayoutPanel1.Margin = new Padding(5);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(830, 171);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(btnSwitchDatabase);
            panel3.Controls.Add(cmbDatabaseMode);
            panel3.Controls.Add(lblActiveDatabase);
            panel3.Controls.Add(label39);
            panel3.Controls.Add(label42);
            panel3.Controls.Add(label43);
            panel3.Location = new Point(420, 5);
            panel3.Margin = new Padding(5);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(15);
            panel3.Size = new Size(405, 161);
            panel3.TabIndex = 2;
            // 
            // btnSwitchDatabase
            // 
            btnSwitchDatabase.BackColor = Color.Turquoise;
            btnSwitchDatabase.FlatAppearance.BorderColor = Color.MintCream;
            btnSwitchDatabase.Location = new Point(203, 86);
            btnSwitchDatabase.Name = "btnSwitchDatabase";
            btnSwitchDatabase.Size = new Size(121, 23);
            btnSwitchDatabase.TabIndex = 10;
            btnSwitchDatabase.Text = "Switch Database";
            btnSwitchDatabase.UseVisualStyleBackColor = false;
            btnSwitchDatabase.Click += btnSwitchDatabase_Click;
            // 
            // cmbDatabaseMode
            // 
            cmbDatabaseMode.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDatabaseMode.FormattingEnabled = true;
            cmbDatabaseMode.Location = new Point(203, 41);
            cmbDatabaseMode.Name = "cmbDatabaseMode";
            cmbDatabaseMode.Size = new Size(152, 23);
            cmbDatabaseMode.TabIndex = 9;
            // 
            // lblActiveDatabase
            // 
            lblActiveDatabase.AutoSize = true;
            lblActiveDatabase.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblActiveDatabase.Location = new Point(203, 132);
            lblActiveDatabase.Name = "lblActiveDatabase";
            lblActiveDatabase.Size = new Size(64, 15);
            lblActiveDatabase.TabIndex = 8;
            lblActiveDatabase.Text = "Connected";
            // 
            // label39
            // 
            label39.AutoSize = true;
            label39.Location = new Point(48, 132);
            label39.Name = "label39";
            label39.Size = new Size(83, 15);
            label39.TabIndex = 4;
            label39.Text = "Database Aktif";
            // 
            // label42
            // 
            label42.AutoSize = true;
            label42.Location = new Point(48, 45);
            label42.Name = "label42";
            label42.Size = new Size(90, 15);
            label42.TabIndex = 1;
            label42.Text = "Nama Database";
            // 
            // label43
            // 
            label43.AutoSize = true;
            label43.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label43.Location = new Point(48, 10);
            label43.Name = "label43";
            label43.Size = new Size(158, 21);
            label43.TabIndex = 0;
            label43.Text = "Informasi Database";
            // 
            // pnlDatabaseInfo
            // 
            pnlDatabaseInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlDatabaseInfo.Controls.Add(lblDatabaseStatusValue);
            pnlDatabaseInfo.Controls.Add(lblDatabasePath);
            pnlDatabaseInfo.Controls.Add(lblDatabaseTypeValue);
            pnlDatabaseInfo.Controls.Add(lblDatabaseNameValue);
            pnlDatabaseInfo.Controls.Add(label21);
            pnlDatabaseInfo.Controls.Add(label20);
            pnlDatabaseInfo.Controls.Add(label19);
            pnlDatabaseInfo.Controls.Add(label18);
            pnlDatabaseInfo.Controls.Add(label17);
            pnlDatabaseInfo.Location = new Point(5, 5);
            pnlDatabaseInfo.Margin = new Padding(5);
            pnlDatabaseInfo.Name = "pnlDatabaseInfo";
            pnlDatabaseInfo.Padding = new Padding(15);
            pnlDatabaseInfo.Size = new Size(405, 161);
            pnlDatabaseInfo.TabIndex = 1;
            // 
            // lblDatabaseStatusValue
            // 
            lblDatabaseStatusValue.AutoSize = true;
            lblDatabaseStatusValue.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDatabaseStatusValue.Location = new Point(143, 132);
            lblDatabaseStatusValue.Name = "lblDatabaseStatusValue";
            lblDatabaseStatusValue.Size = new Size(64, 15);
            lblDatabaseStatusValue.TabIndex = 8;
            lblDatabaseStatusValue.Text = "Connected";
            // 
            // lblDatabasePath
            // 
            lblDatabasePath.AutoSize = true;
            lblDatabasePath.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDatabasePath.Location = new Point(143, 103);
            lblDatabasePath.Name = "lblDatabasePath";
            lblDatabasePath.Size = new Size(82, 15);
            lblDatabasePath.TabIndex = 7;
            lblDatabasePath.Text = "LocalAppData";
            // 
            // lblDatabaseTypeValue
            // 
            lblDatabaseTypeValue.AutoSize = true;
            lblDatabaseTypeValue.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDatabaseTypeValue.Location = new Point(143, 74);
            lblDatabaseTypeValue.Name = "lblDatabaseTypeValue";
            lblDatabaseTypeValue.Size = new Size(42, 15);
            lblDatabaseTypeValue.TabIndex = 6;
            lblDatabaseTypeValue.Text = "SQLite";
            // 
            // lblDatabaseNameValue
            // 
            lblDatabaseNameValue.AutoSize = true;
            lblDatabaseNameValue.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDatabaseNameValue.Location = new Point(143, 45);
            lblDatabaseNameValue.Name = "lblDatabaseNameValue";
            lblDatabaseNameValue.Size = new Size(87, 15);
            lblDatabaseNameValue.TabIndex = 5;
            lblDatabaseNameValue.Text = "ordertracker.db";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(33, 132);
            label21.Name = "label21";
            label21.Size = new Size(39, 15);
            label21.TabIndex = 4;
            label21.Text = "Status";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(33, 103);
            label20.Name = "label20";
            label20.Size = new Size(91, 15);
            label20.TabIndex = 3;
            label20.Text = "Lokasi Database";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(33, 74);
            label19.Name = "label19";
            label19.Size = new Size(81, 15);
            label19.TabIndex = 2;
            label19.Text = "Tipe Database";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(33, 45);
            label18.Name = "label18";
            label18.Size = new Size(90, 15);
            label18.TabIndex = 1;
            label18.Text = "Nama Database";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.Location = new Point(33, 10);
            label17.Name = "label17";
            label17.Size = new Size(158, 21);
            label17.TabIndex = 0;
            label17.Text = "Informasi Database";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(878, 577);
            Controls.Add(tabMain);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "OrderTracker";
            WindowState = FormWindowState.Maximized;
            tabMain.ResumeLayout(false);
            tabDashboard.ResumeLayout(false);
            tlpDashboard.ResumeLayout(false);
            tlpRecentOrders.ResumeLayout(false);
            tlpRecentOrders.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentOrders).EndInit();
            cmsOrderActions.ResumeLayout(false);
            tlpCards.ResumeLayout(false);
            pnlTotalOrders.ResumeLayout(false);
            pnlTotalOrders.PerformLayout();
            pnlActiveOrders.ResumeLayout(false);
            pnlActiveOrders.PerformLayout();
            pnlCompletedOrders.ResumeLayout(false);
            pnlCompletedOrders.PerformLayout();
            pnlPendingItems.ResumeLayout(false);
            pnlPendingItems.PerformLayout();
            tlpSearch.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            tabOrder.ResumeLayout(false);
            tlpOrderLayout.ResumeLayout(false);
            pnlOrderHeader.ResumeLayout(false);
            pnlOrderHeader.PerformLayout();
            splitOrderContent.Panel1.ResumeLayout(false);
            splitOrderContent.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitOrderContent).EndInit();
            splitOrderContent.ResumeLayout(false);
            tabOrderItems.ResumeLayout(false);
            tabProses.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).EndInit();
            tabBeres.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBeres).EndInit();
            tlpActivityLog.ResumeLayout(false);
            tlpActivityLog.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvActivityLog).EndInit();
            tabDatabase.ResumeLayout(false);
            tlpDatabaseLayout.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tlpBackupRestore.ResumeLayout(false);
            pnlRestore.ResumeLayout(false);
            pnlRestore.PerformLayout();
            pnlBackup.ResumeLayout(false);
            pnlBackup.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            pnlDatabaseInfo.ResumeLayout(false);
            pnlDatabaseInfo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain;
        private TabPage tabDashboard;
        private TableLayoutPanel tlpDashboard;
        private TabPage tabOrder;
        private TabPage tabDatabase;
        private TableLayoutPanel tlpCards;
        private Panel pnlTotalOrders;
        private Panel pnlActiveOrders;
        private Panel pnlCompletedOrders;
        private Panel pnlPendingItems;
        private Label lblTotalOrdersValue;
        private Label label1;
        private Label lblActiveOrdersValue;
        private Label label3;
        private Label lblCompletedOrdersValue;
        private Label label5;
        private Label lblPendingItemsValue;
        private Label label7;
        private Label label2;
        private Label label4;
        private Label label6;
        private Label label8;
        private TableLayoutPanel tlpSearch;
        private ContextMenuStrip cmsOrderActions;
        private ToolStripMenuItem tsmiDeleteOrder;
        private TableLayoutPanel tlpOrderLayout;
        private Panel pnlOrderHeader;
        private SplitContainer splitOrderContent;
        private TextBox txtOrderNumber;
        private Label label10;
        private TextBox txtSchoolName;
        private Label label11;
        private TextBox txtTeacherName;
        private Label label12;
        private TextBox txtPhone;
        private Label label13;
        private Button btnCancel;
        private Button btnSave;
        private TextBox txtPIC;
        private Label label15;
        private Label label14;
        private DateTimePicker dtpOrderDate;
        private TabControl tabOrderItems;
        private TabPage tabProses;
        private TabPage tabBeres;
        private DataGridView dgvBeres;
        private DataGridView dgvOrderItems;
        private TableLayoutPanel tlpActivityLog;
        private Label label16;
        private DataGridView dgvActivityLog;
        private TableLayoutPanel tlpDatabaseLayout;
        private TableLayoutPanel tlpBackupRestore;
        private Panel pnlBackup;
        private Label label23;
        private Button btnBackup;
        private Label label22;
        private Panel panel1;
        private Label label27;
        private Label lblLastBackupSIze;
        private Label lblLastBackupLocation;
        private Label lblLastBackupDate;
        private Label label31;
        private Label label32;
        private Label label33;
        private Label label34;
        private Label label35;
        private Panel pnlRestore;
        private Label label25;
        private Button btnRestore;
        private Label label26;
        private DataGridViewTextBoxColumn colActivityTime;
        private DataGridViewTextBoxColumn colActivityDescription;
        private TextBox txtNotes;
        private Label label36;
        private Button btnAddNotes;
        private TableLayoutPanel tlpRecentOrders;
        private Label label37;
        private DataGridView dgvRecentOrders;
        private Panel panel2;
        private ComboBox cmbStatusOrder;
        private Label label38;
        private TextBox txtCari;
        private Label label9;
        private Button btnReset;
        private DataGridViewTextBoxColumn colOrderNumber;
        private DataGridViewTextBoxColumn colUrgency;
        private DataGridViewTextBoxColumn colSchoolName;
        private DataGridViewTextBoxColumn colOrderDate;
        private DataGridViewTextBoxColumn colOrderStatus;
        private DataGridViewTextBoxColumn colID;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel3;
        private Button btnSwitchDatabase;
        private ComboBox cmbDatabaseMode;
        private Label lblActiveDatabase;
        private Label label39;
        private Label label42;
        private Label label43;
        private Panel pnlDatabaseInfo;
        private Label lblDatabaseStatusValue;
        private Label lblDatabasePath;
        private Label lblDatabaseTypeValue;
        private Label lblDatabaseNameValue;
        private Label label21;
        private Label label20;
        private Label label19;
        private Label label18;
        private Label label17;
        private Button btnPrint;
        private DataGridViewTextBoxColumn colItemName;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colUnitPrice;
        private DataGridViewTextBoxColumn colReceived;
        private DataGridViewTextBoxColumn colRemaining;
        private DataGridViewTextBoxColumn colDescription;
        private DataGridViewTextBoxColumn colStatus;
    }
}
