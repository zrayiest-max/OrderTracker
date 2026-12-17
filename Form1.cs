using OrderTracker.Data;
using OrderTracker.Models;
using OrderTracker.Services;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Drawing.Printing;

namespace OrderTracker
{
    public partial class Form1 : Form
    {
        private readonly OrderService _orderService = new OrderService();
        private readonly OrderItemService _orderItemService = new OrderItemService();
        private readonly ActivityLogService _activityLogService = new ActivityLogService();
        private readonly OrderArrivalService _orderArrivalService = new OrderArrivalService();
        private readonly OrderNumberService _orderNumberService = new OrderNumberService();
        private readonly BackupInfoService _backupInfoService = new BackupInfoService();

        private DataGridViewTextBoxColumn colOrderId;
        private bool _isOpeningExistingOrder = false;
        private int? _currentOrderId = null;
        private bool _isEditMode = false;
        private PrintDocument _printDocument;
        private BindingList<OrderItem> _orderItems = new BindingList<OrderItem>();
        private BindingList<OrderItem> _processingItems = new BindingList<OrderItem>();
        private BindingList<OrderItem> _completedItems = new BindingList<OrderItem>();

        public Form1()
        {
            InitializeComponent();
            colUnitPrice.DefaultCellStyle.Format = "N0";
            dgvOrderItems.DefaultValuesNeeded += dgvOrderItems_DefaultValuesNeeded;
            SetAllTextBoxesUppercase(this);
            tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;
            dgvOrderItems.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
            ConfigureCompletedItemsGrid();
            colOrderId = new DataGridViewTextBoxColumn();
            cmbStatusOrder.SelectedIndex = 0;
            cmbDatabaseMode.Items.Clear();

            cmbDatabaseMode.Items.Add("Production");
            cmbDatabaseMode.Items.Add("Testing");

            cmbDatabaseMode.SelectedItem = DatabaseManager.Mode.ToString();

            lblActiveDatabase.Text =
                $"Database Aktif: {DatabaseManager.Mode}";
            _printDocument = new PrintDocument();
            _printDocument.DefaultPageSettings.PaperSize =
                new PaperSize("A4", 827, 1169);

            _printDocument.DefaultPageSettings.Landscape = false;

            _printDocument.PrintPage += PrintDocument_PrintPage;
            LoadLastBackupInfo();
            LoadDatabaseInfo();
            LoadDashboard();
            LoadRecentOrders();
        }
        // Tangkap Enter di level Form sebelum perilaku bawaan DataGridView.
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter &&
                dgvOrderItems.ContainsFocus &&
                dgvOrderItems.CurrentCell != null)
            {
                MoveToNextOrderItemCell();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void MoveToNextOrderItemCell()
        {
            if (dgvOrderItems.CurrentCell == null)
                return;

            int currentRow = dgvOrderItems.CurrentCell.RowIndex;
            string currentColumnName = dgvOrderItems.CurrentCell.OwningColumn.Name;

            // Jika validasi cell gagal, jangan pindahkan kursor.
            if (!dgvOrderItems.EndEdit())
                return;

            string[] editableColumns =
            {
                "colItemName",
                "colQuantity",
                "colUnitPrice",
                "colReceived",
                "colDescription"
            };

            int currentIndex = Array.IndexOf(editableColumns, currentColumnName);
            if (currentIndex < 0)
                return;

            int nextRow = currentRow;
            string nextColumnName;

            if (currentIndex < editableColumns.Length - 1)
            {
                nextColumnName = editableColumns[currentIndex + 1];
            }
            else
            {
                nextRow++;
                nextColumnName = "colItemName";

                // Pada grid tanpa data binding, buat baris jika placeholder tidak tersedia.
                if (nextRow >= dgvOrderItems.Rows.Count)
                {
                    if (dgvOrderItems.DataSource == null &&
                        !dgvOrderItems.AllowUserToAddRows)
                    {
                        nextRow = dgvOrderItems.Rows.Add();
                    }
                    else
                    {
                        return;
                    }
                }
            }

            int nextColumnIndex = dgvOrderItems.Columns[nextColumnName].Index;
            DataGridViewCell nextCell = dgvOrderItems.Rows[nextRow].Cells[nextColumnIndex];

            if (!nextCell.Visible || nextCell.ReadOnly)
                return;

            dgvOrderItems.CurrentCell = nextCell;
            dgvOrderItems.BeginEdit(true);
        }

        private void SetAllTextBoxesUppercase(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextBox textBox)
                {
                    textBox.CharacterCasing = CharacterCasing.Upper;
                }

                if (control.HasChildren)
                {
                    SetAllTextBoxesUppercase(control);
                }
            }
        }

        private void LoadDashboard()
        {
            lblTotalOrdersValue.Text =
                _orderService.GetTotalOrderCount().ToString();

            lblActiveOrdersValue.Text =
                _orderService.GetActiveOrderCount().ToString();

            lblCompletedOrdersValue.Text =
                _orderService.GetCompletedOrderCount().ToString();

            lblPendingItemsValue.Text =
                _orderService.GetPendingItemCount().ToString();
        }

        private void LoadDatabaseInfo()
        {
            lblDatabaseNameValue.Text = DatabaseManager.DatabaseName;
            lblDatabaseTypeValue.Text = "SQLite";
            lblDatabasePath.Text = DatabaseManager.DatabaseLocation;
            lblDatabaseTypeValue.Text = DatabaseManager.DatabaseExtension;

            lblDatabaseStatusValue.Text = DatabaseManager.IsConnected()
                ? "Connected"
                : "Disconnected";
        }
        private void LoadLastBackupInfo()
        {
            var backupInfo = _backupInfoService.Load();

            if (backupInfo == null)
                return;

            if (!File.Exists(backupInfo.BackupPath))
            {
                lblLastBackupDate.Text = "-";
                lblLastBackupLocation.Text = "-";
                lblLastBackupSIze.Text = "-";
                return;
            }

            UpdateLastBackupInfo(backupInfo.BackupPath);
        }
        private void UpdateLastBackupInfo(string backupPath)
        {
            var fileInfo = new FileInfo(backupPath);

            lblLastBackupDate.Text =
                fileInfo.LastWriteTime.ToString("dd/MM/yyyy HH:mm:ss");

            lblLastBackupLocation.Text = fileInfo.FullName;

            double sizeInMB = fileInfo.Length / (1024.0 * 1024.0);

            lblLastBackupSIze.Text = sizeInMB >= 1
                ? $"{sizeInMB:F2} MB"
                : $"{fileInfo.Length / 1024.0:F2} KB";
        }

        private void LoadRecentOrders()
        {
            var orders = _orderService.GetRecentOrders();
            orders = orders
                // Status: Order aktif lebih dahulu, lalu Selesai/Dibatalkan.
                .OrderBy(x =>
                    x.Status == "Selesai" || x.Status == "Dibatalkan" ? 1 : 0)
                // Urgency: prioritas tertinggi ditampilkan lebih dahulu.
                .ThenByDescending(x =>
                    x.Urgency == "Sangat Urgent" ? 4 :
                    x.Urgency == "Urgent" ? 3 :
                    x.Urgency == "Perhatian" ? 2 :
                    x.Urgency == "Normal" ? 1 : 0)
                // Dalam tingkat urgency yang sama, tanggal order terlama lebih dahulu.
                .ThenBy(x => x.OrderDate)
                .ToList();
            dgvRecentOrders.AutoGenerateColumns = false;

            dgvRecentOrders.DataSource = orders;

            colID.DataPropertyName = nameof(RecentOrder.Id);
            colOrderNumber.DataPropertyName = nameof(RecentOrder.OrderNumber);
            colSchoolName.DataPropertyName = nameof(RecentOrder.SchoolName);
            colOrderDate.DataPropertyName = nameof(RecentOrder.OrderDate);
            colOrderStatus.DataPropertyName = nameof(RecentOrder.Status);
            colUrgency.DataPropertyName = nameof(RecentOrder.Urgency);
            colUrgency.HeaderText = "Urgency";
            colOrderDate.DefaultCellStyle.Format = "dd/MM/yyyy";
            colOrderDate.Visible = true;

            colOrderDate.DefaultCellStyle.Format = "dd/MMM/yyyy";
            colOrderDate.DefaultCellStyle.FormatProvider =
                System.Globalization.CultureInfo.GetCultureInfo("en-US");
        }

        private void dgvRecentOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var selectedRow = dgvRecentOrders.Rows[e.RowIndex];
            int orderId;

            if (selectedRow.DataBoundItem is RecentOrder recentOrder)
            {
                orderId = recentOrder.Id;
            }
            else if (selectedRow.DataBoundItem is UnfinishedItemSearchResult searchResult)
            {
                orderId = searchResult.OrderId;
            }
            else
            {
                return;
            }

            try
            {
                _isOpeningExistingOrder = true;

                tabMain.SelectedTab = tabOrder;

                LoadOrderDetails(orderId);
            }
            finally
            {
                _isOpeningExistingOrder = false;
            }
        }

        private void ConfigureCompletedItemsGrid()
        {
            dgvBeres.AutoGenerateColumns = false;

            // Gunakan definisi kolom yang sama agar tampilan kedua tab konsisten.
            foreach (DataGridViewColumn column in dgvOrderItems.Columns)
            {
                var clonedColumn = (DataGridViewColumn)column.Clone();
                clonedColumn.ReadOnly = true;
                clonedColumn.DataPropertyName = column.Name switch
                {
                    "colItemName" => nameof(OrderItem.ItemName),
                    "colQuantity" => nameof(OrderItem.Quantity),
                    "colUnitPrice" => nameof(OrderItem.UnitPrice),
                    "colReceived" => nameof(OrderItem.PendingReceivedQuantity),
                    "colRemaining" => nameof(OrderItem.RemainingQuantity),
                    "colDescription" => nameof(OrderItem.Description),
                    "colStatus" => nameof(OrderItem.Status),
                    _ => column.DataPropertyName
                };
                dgvBeres.Columns.Add(clonedColumn);
            }

            dgvBeres.DataSource = _completedItems;
        }

        private void RefreshOrderItemTabs()
        {
            _processingItems.Clear();
            _completedItems.Clear();

            foreach (OrderItem item in _orderItems)
            {
                if (item.Status == "Beres")
                    _completedItems.Add(item);
                else
                    _processingItems.Add(item);
            }

            if (!ReferenceEquals(dgvOrderItems.DataSource, _processingItems))
                dgvOrderItems.DataSource = _processingItems;

            if (!ReferenceEquals(dgvBeres.DataSource, _completedItems))
                dgvBeres.DataSource = _completedItems;
        }

        private void LoadOrderDetails(int orderId)
        {
            // 1. Ambil informasi order
            var order = _orderService.GetOrderById(orderId);

            if (order == null)
            {
                MessageBox.Show("Order tidak ditemukan.");
                return;
            }

            _currentOrderId = orderId;
            _isEditMode = true;

            // 2. Isi informasi order
            txtOrderNumber.Text = order.OrderNumber;
            txtSchoolName.Text = order.SchoolName;
            txtTeacherName.Text = order.TeacherName ?? "";
            txtPhone.Text = order.Phone ?? "";
            dtpOrderDate.Value = order.OrderDate;
            txtPIC.Text = order.PIC;

            // 3. Ambil daftar barang
            var items = _orderItemService.GetOrderItems(orderId);

            dgvOrderItems.AutoGenerateColumns = false;

            colItemName.DataPropertyName = nameof(OrderItem.ItemName);
            colQuantity.DataPropertyName = nameof(OrderItem.Quantity);
            colUnitPrice.DataPropertyName = nameof(OrderItem.UnitPrice);
            //colReceived.DataPropertyName = nameof(OrderItem.ReceivedQuantity);

            // Input penerimaan sementara
            colReceived.DataPropertyName = nameof(OrderItem.PendingReceivedQuantity);

            colDescription.DataPropertyName = nameof(OrderItem.Description);
            colStatus.DataPropertyName = nameof(OrderItem.Status);

            // Sisa dihitung dari Quantity - ReceivedQuantity
            colRemaining.DataPropertyName = nameof(OrderItem.RemainingQuantity);

            _orderItems = new BindingList<OrderItem>(items);
            _processingItems = new BindingList<OrderItem>();
            _completedItems = new BindingList<OrderItem>();
            dgvBeres.DataSource = _completedItems;
            RefreshOrderItemTabs();

            // 4. Ambil Activity Log
            var logs = _activityLogService.GetActivityLogsByOrderId(orderId);

            dgvActivityLog.AutoGenerateColumns = false;

            colActivityTime.DataPropertyName = nameof(ActivityLog.OccurredAt);
            colActivityDescription.DataPropertyName = nameof(ActivityLog.Description);

            colActivityTime.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

            dgvActivityLog.DataSource = logs;
        }

        private void dgvOrderItems_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvOrderItems.Columns[e.ColumnIndex].Name != "colReceived")
            {
                RefreshOrderItemTabs();
                return;
            }

            var row = dgvOrderItems.Rows[e.RowIndex];

            if (row.DataBoundItem is not OrderItem item)
                return;

            string input = row.Cells["colReceived"].Value?.ToString()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(input))
            {
                item.PendingReceivedQuantity = 0;
                dgvOrderItems.Refresh();
                return;
            }

            if (!int.TryParse(input, out int quantityReceived) ||
                quantityReceived < 0)
            {
                MessageBox.Show("Jumlah diterima tidak valid.");
                item.PendingReceivedQuantity = 0;
                row.Cells["colReceived"].Value = null;
                dgvOrderItems.Refresh();
                return;
            }

            int remainingBeforePending =
                item.Quantity - item.ReceivedQuantity;

            if (quantityReceived > remainingBeforePending)
            {
                MessageBox.Show(
                    $"Jumlah diterima tidak boleh melebihi sisa {remainingBeforePending}.");

                item.PendingReceivedQuantity = 0;
                row.Cells["colReceived"].Value = null;
                dgvOrderItems.Refresh();
                return;
            }

            item.PendingReceivedQuantity = quantityReceived;

            dgvOrderItems.Refresh();
            RefreshOrderItemTabs();
        }

        private void dgvOrderItems_KeyDown(object sender, KeyEventArgs e)
        {
            // Proses hanya ketika tombol Delete ditekan
            if (e.KeyCode != Keys.Delete)
                return;

            // Jangan hapus ketika sedang mengetik di dalam cell
            if (dgvOrderItems.IsCurrentCellInEditMode)
                return;

            if (dgvOrderItems.CurrentRow == null ||
                dgvOrderItems.CurrentRow.IsNewRow)
                return;

            if (dgvOrderItems.CurrentRow.DataBoundItem is not OrderItem item)
                return;

            e.Handled = true;
            e.SuppressKeyPress = true;

            // Konfirmasi penghapusan
            var result = MessageBox.Show(
                $"Yakin ingin menghapus item '{item.ItemName}'?",
                "Konfirmasi Hapus Item",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                // Item baru yang belum tersimpan cukup dihapus dari BindingList
                if (item.Id == 0)
                {
                    _orderItems.Remove(item);
                    RefreshOrderItemTabs();
                    return;
                }

                // Item lama menggunakan soft delete
                _orderItemService.SoftDeleteOrderItem(item.Id);

                // Muat ulang detail dan Activity Log
                LoadOrderDetails(item.OrderId);

                MessageBox.Show(
                    "Item berhasil dihapus.",
                    "Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Gagal Menghapus Item",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Hanya proses jika tab Order dipilih secara manual
            if (tabMain.SelectedTab != tabOrder || _isOpeningExistingOrder)
                return;

            PrepareNewOrder();
        }

        private void PrepareNewOrder()
        {
            _currentOrderId = null;
            _isEditMode = false;

            // Generate nomor Order berdasarkan tanggal komputer
            txtOrderNumber.Text =
                _orderNumberService.GenerateNextOrderNumber(DateTime.Today);

            // Kosongkan informasi Order
            txtSchoolName.Clear();
            txtTeacherName.Clear();
            txtPhone.Clear();
            txtPIC.Clear();

            // Tanggal Order default hari ini
            dtpOrderDate.Value = DateTime.Today;

            // Kosongkan daftar barang dari order sebelumnya.
            dgvOrderItems.CancelEdit();
            dgvOrderItems.DataSource = null;
            dgvBeres.DataSource = null;
            _orderItems.Clear();
            _processingItems.Clear();
            _completedItems.Clear();

            // Hapus semua baris input lama, tetapi pertahankan placeholder baris baru.
            for (int i = dgvOrderItems.Rows.Count - 1; i >= 0; i--)
            {
                if (!dgvOrderItems.Rows[i].IsNewRow)
                {
                    dgvOrderItems.Rows.RemoveAt(i);
                }
            }

            // Kosongkan Activity Log
            dgvActivityLog.DataSource = null;
        }

        private void SaveExistingOrder()
        {
            try
            {
                if (!_currentOrderId.HasValue)
                    throw new Exception("ID Order tidak ditemukan.");

                if (string.IsNullOrWhiteSpace(txtSchoolName.Text))
                {
                    MessageBox.Show("Nama sekolah wajib diisi.");
                    txtSchoolName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPIC.Text))
                {
                    MessageBox.Show("PIC wajib diisi.");
                    txtPIC.Focus();
                    return;
                }

                // Selesaikan proses edit pada grid
                dgvOrderItems.EndEdit();

                List<OrderItem> items = _orderItems.ToList();

                if (items.Count == 0)
                    throw new Exception("Order harus memiliki minimal satu item.");

                // Update header Order
                var order = new Order
                {
                    Id = _currentOrderId.Value,
                    OrderNumber = txtOrderNumber.Text,
                    SchoolName = txtSchoolName.Text.Trim(),
                    TeacherName = txtTeacherName.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    PIC = txtPIC.Text.Trim(),
                    OrderDate = dtpOrderDate.Value.Date
                };

                _orderService.UpdateOrder(order);

                // Simpan perubahan item
                foreach (var item in items)
                {
                    if (string.IsNullOrWhiteSpace(item.ItemName))
                        throw new Exception("Nama barang tidak boleh kosong.");

                    if (item.Quantity < 1)
                        throw new Exception(
                            $"Quantity item {item.ItemName} harus minimal 1.");

                    if (item.UnitPrice.HasValue && item.UnitPrice.Value < 0)
                        throw new Exception(
                            $"Harga item {item.ItemName} tidak valid.");

                    if (item.Id == 0)
                    {
                        // Item baru
                        item.OrderId = _currentOrderId.Value;

                        _orderItemService.AddOrderItem(item);
                    }
                    else
                    {
                        // Item lama
                        _orderItemService.UpdateOrderItem(item);
                    }
                }

                // Simpan penerimaan barang yang masih pending
                foreach (var item in items)
                {
                    if (item.PendingReceivedQuantity <= 0)
                        continue;

                    _orderArrivalService.AddArrival(new OrderArrival
                    {
                        OrderItemId = item.Id,
                        QuantityReceived = item.PendingReceivedQuantity,
                        ArrivalDate = DateTime.Today
                    });
                }

                MessageBox.Show(
                    "Perubahan Order berhasil disimpan.",
                    "Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Refresh seluruh tampilan
                LoadOrderDetails(_currentOrderId.Value);
                LoadDashboard();
                LoadRecentOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Gagal Menyimpan Perubahan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Untuk sementara kita kerjakan penyimpanan Order baru dulu.
            if (_isEditMode)
            {
                SaveExistingOrder();
                return;
            }

            try
            {
                // Validasi header
                if (string.IsNullOrWhiteSpace(txtSchoolName.Text))
                {
                    MessageBox.Show("Nama sekolah wajib diisi.");
                    txtSchoolName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPIC.Text))
                {
                    MessageBox.Show("PIC wajib diisi.");
                    txtPIC.Focus();
                    return;
                }

                var items = new List<OrderItem>();

                // Ambil semua item dari DataGridView
                foreach (DataGridViewRow row in dgvOrderItems.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    string itemName =
                        row.Cells["colItemName"].Value?.ToString()?.Trim() ?? "";

                    // Abaikan baris yang benar-benar kosong
                    if (string.IsNullOrWhiteSpace(itemName))
                        continue;

                    if (!int.TryParse(
                        row.Cells["colQuantity"].Value?.ToString(),
                        out int quantity) || quantity < 1)
                    {
                        MessageBox.Show($"Quantity untuk item {itemName} tidak valid.");
                        return;
                    }

                    int? unitPrice = null;
                    string priceText =
                        row.Cells["colUnitPrice"].Value?.ToString()?.Trim() ?? "";

                    if (!string.IsNullOrWhiteSpace(priceText))
                    {
                        if (!int.TryParse(priceText, out int price) || price < 0)
                        {
                            MessageBox.Show($"Harga untuk item {itemName} tidak valid.");
                            return;
                        }

                        unitPrice = price;
                    }

                    items.Add(new OrderItem
                    {
                        ItemName = itemName,
                        Quantity = quantity,
                        UnitPrice = unitPrice,
                        Description =
                            row.Cells["colDescription"].Value?.ToString()
                    });
                }

                if (items.Count == 0)
                {
                    MessageBox.Show("Minimal harus ada satu item.");
                    return;
                }

                var order = new Order
                {
                    OrderNumber = txtOrderNumber.Text,
                    SchoolName = txtSchoolName.Text.Trim(),
                    TeacherName = txtTeacherName.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    PIC = txtPIC.Text.Trim(),
                    OrderDate = dtpOrderDate.Value.Date
                };

                // Simpan header, item, dan Activity Log sekaligus
                int orderId = _orderService.CreateOrderWithItems(order, items);

                MessageBox.Show(
                    $"Order berhasil disimpan.\nNomor: {order.OrderNumber}",
                    "Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Kembali ke Dashboard
                LoadDashboard();
                LoadRecentOrders();
                tabMain.SelectedTab = tabDashboard;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Gagal Menyimpan Order",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            tabMain.SelectedTab = tabDashboard;
        }

        private void btnAddNotes_Click(object sender, EventArgs e)
        {
            if (!_currentOrderId.HasValue)
            {
                MessageBox.Show(
                    "Simpan Order Terlebih Dahulu sebelum menambahkan Notes.",
                    "Informasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            string notes = txtNotes.Text.Trim();
            if (string.IsNullOrWhiteSpace(notes))
            {
                MessageBox.Show(
                    "Notes tidak boleh kosong.",
                    "Validasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNotes.Focus();
                return;
            }
            try
            {
                _activityLogService.AddManualNote(
                    _currentOrderId.Value,
                    notes);

                // Refresh Activity Log
                var logs = _activityLogService.GetActivityLogsByOrderId(
                    _currentOrderId.Value);

                dgvActivityLog.DataSource = logs;

                // Kosongkan Notes setelah berhasil disimpan
                txtNotes.Clear();

                MessageBox.Show(
                    "Notes berhasil ditambahkan.",
                    "Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Gagal Menambahkan Notes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvOrderItems_DefaultValuesNeeded(object sender, DataGridViewRowEventArgs e)
        {
            e.Row.Cells["colQuantity"].Value = 0;
            e.Row.Cells["colReceived"].Value = 0;
            e.Row.Cells["colRemaining"].Value = 0;
            e.Row.Cells["colStatus"].Value = "Proses";
        }

        private void dgvOrderItems_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            string columnName =
                dgvOrderItems.Columns[e.ColumnIndex].Name;

            if (columnName == "colQuantity" ||
                columnName == "colReceived")
            {
                // Pada Order baru, grid belum terikat ke model.
                // Hitung Sisa langsung dari Quantity - Diterima.
                if (dgvOrderItems.DataSource == null)
                {
                    DataGridViewRow row = dgvOrderItems.Rows[e.RowIndex];

                    int.TryParse(row.Cells["colQuantity"].Value?.ToString(), out int quantity);
                    int.TryParse(row.Cells["colReceived"].Value?.ToString(), out int received);

                    row.Cells["colRemaining"].Value = quantity - received;
                }

                dgvOrderItems.Refresh();
            }
        }

        private void tsmiDeleteOrder_Click(object sender, EventArgs e)
        {
            if (dgvRecentOrders.CurrentRow == null)
            {
                MessageBox.Show("Pilih Order yang ingin dihapus.");
                return;
            }

            int orderId = Convert.ToInt32(
                dgvRecentOrders.CurrentRow.Cells["colID"].Value
            );

            DialogResult result = MessageBox.Show(
                "Yakin ingin menghapus Order ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                _orderService.SoftDeleteOrder(orderId);

                MessageBox.Show(
                    "Order berhasil dihapus.",
                    "Informasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadDashboard();
                LoadRecentOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Gagal menghapus Order: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void tlpRecentOrders_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void tlpSearch_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtCari_TextChanged(object sender, EventArgs e)
        {

        }

        private void ApplyOrderFilter()
        {
            string keyword = txtCari.Text.Trim();
            string status = cmbStatusOrder.Text;

            if (string.IsNullOrWhiteSpace(keyword))
            {
                if (status == "Semua Status")
                {
                    LoadRecentOrders();
                    return;
                }

                var orders = _orderService.GetOrdersByStatus(status);
                dgvRecentOrders.DataSource = orders;

                colID.DataPropertyName = nameof(RecentOrder.Id);
                colOrderNumber.DataPropertyName = nameof(RecentOrder.OrderNumber);
                colSchoolName.DataPropertyName = nameof(RecentOrder.SchoolName);
                colOrderDate.DataPropertyName = nameof(RecentOrder.OrderDate);
                colOrderStatus.DataPropertyName = nameof(RecentOrder.Status);

                colOrderDate.DefaultCellStyle.Format = "dd/MM/yyyy";
                colOrderDate.Visible = true;
                colUrgency.DataPropertyName = nameof(RecentOrder.Urgency);
                colUrgency.HeaderText = "Urgency";
                return;
            }

            var results = _orderItemService.SearchUnfinishedItems(keyword, status);

            dgvRecentOrders.DataSource = results;

            colID.DataPropertyName = nameof(UnfinishedItemSearchResult.OrderItemId);
            colOrderNumber.DataPropertyName = nameof(UnfinishedItemSearchResult.OrderNumber);
            colSchoolName.DataPropertyName = nameof(UnfinishedItemSearchResult.SchoolName);
            colOrderStatus.DataPropertyName = nameof(UnfinishedItemSearchResult.Status);
            colUrgency.DataPropertyName = nameof(UnfinishedItemSearchResult.ItemName);
            colUrgency.HeaderText = "Nama Barang";
            colOrderDate.Visible = false;
        }

        private void txtCari_TextChanged_1(object sender, EventArgs e)
        {
            ApplyOrderFilter();
        }

        private void cmbStatusOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyOrderFilter();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtCari.Clear();
            cmbStatusOrder.SelectedIndex = 0;
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            using SaveFileDialog dialog = new SaveFileDialog();

            dialog.Title = "Backup Database";
            dialog.Filter = "SQLite Database (*.db)|*.db";
            dialog.FileName = $"OrderTracker_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.db";

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                DatabaseManager.BackupDatabase(dialog.FileName);

                var backupInfo = new BackupInfo
                {
                    BackupDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    BackupPath = dialog.FileName
                };

                _backupInfoService.Save(backupInfo);

                UpdateLastBackupInfo(dialog.FileName);
                MessageBox.Show(
                    "Backup database berhasil!",
                    "Backup",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Backup gagal: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog();

            dialog.Title = "Pilih File Backup";
            dialog.Filter = "SQLite Database (*.db)|*.db";
            dialog.CheckFileExists = true;

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            var confirm = MessageBox.Show(
                "Restore akan mengganti seluruh isi database aktif.\n\n" +
                "Apakah kamu yakin ingin melanjutkan?",
                "Konfirmasi Restore",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                DatabaseManager.RestoreDatabase(dialog.FileName);

                MessageBox.Show(
                    "Restore database berhasil!",
                    "Restore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadDashboard();
                LoadRecentOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Restore gagal: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvRecentOrders_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvRecentOrders.Columns[e.ColumnIndex].Name != "colUrgency")
                return;

            if (e.Value == null)
                return;

            switch (e.Value.ToString())
            {
                case "Normal":
                    e.CellStyle.BackColor = Color.LightGreen;
                    break;

                case "Perhatian":
                    e.CellStyle.BackColor = Color.LightYellow;
                    break;

                case "Urgent":
                    e.CellStyle.BackColor = Color.Orange;
                    break;

                case "Sangat Urgent":
                    e.CellStyle.BackColor = Color.LightCoral;
                    break;
            }
        }

        private void btnSwitchDatabase_Click(object sender, EventArgs e)
        {
            var selectedMode = cmbDatabaseMode.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedMode))
                return;

            var newMode = Enum.Parse<DatabaseMode>(selectedMode);

            if (newMode == DatabaseManager.Mode)
            {
                MessageBox.Show("Database tersebut sudah aktif.");
                return;
            }

            var confirm = MessageBox.Show(
                $"Yakin ingin beralih ke database {newMode}?",
                "Konfirmasi Switch Database",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                DatabaseManager.SwitchDatabase(newMode);

                lblActiveDatabase.Text = $"Database Aktif: {newMode}";

                LoadDatabaseInfo();
                LoadLastBackupInfo();
                LoadDashboard();
                LoadRecentOrders();

                MessageBox.Show(
                    $"Berhasil beralih ke database {newMode}.",
                    "Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Gagal mengganti database:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvOrderItems_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox textBox)
            {
                // Tetap gunakan huruf kapital.
                textBox.CharacterCasing = CharacterCasing.Upper;
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            using (Font titleFont = new Font("Arial", 16, FontStyle.Bold))
            using (Font headerFont = new Font("Arial", 11, FontStyle.Bold))
            using (Font bodyFont = new Font("Arial", 10, FontStyle.Regular))
            using (Pen pen = new Pen(Color.Black, 1))
            {
                int x = 50;
                int y = 50;

                e.Graphics.DrawString(
                    "DAFTAR PERSIAPAN BARANG",
                    titleFont,
                    Brushes.Black,
                    x,
                    y
                );

                y += 40;

                e.Graphics.DrawString(
                    $"Nomor Order : {txtOrderNumber.Text}",
                    headerFont,
                    Brushes.Black,
                    x,
                    y
                );

                y += 25;

                e.Graphics.DrawString(
                    $"Nama Sekolah : {txtSchoolName.Text}",
                    headerFont,
                    Brushes.Black,
                    x,
                    y
                );

                y += 40;
                int tableX = x;
                int colNameWidth = 300;
                int colRemainingWidth = 120;
                int colCheckWidth = 100;
                int rowHeight = 30;

                // Header tabel
                e.Graphics.DrawRectangle(pen, tableX, y, colNameWidth, rowHeight);
                e.Graphics.DrawRectangle(pen, tableX + colNameWidth, y, colRemainingWidth, rowHeight);
                e.Graphics.DrawRectangle(pen, tableX + colNameWidth + colRemainingWidth, y, colCheckWidth, rowHeight);

                e.Graphics.DrawString("Nama Barang", headerFont, Brushes.Black, tableX + 5, y + 7);
                e.Graphics.DrawString("Sisa Barang", headerFont, Brushes.Black, tableX + colNameWidth + 5, y + 7);
                e.Graphics.DrawString("Checklist", headerFont, Brushes.Black, tableX + colNameWidth + colRemainingWidth + 5, y + 7);

                y += rowHeight;
                foreach (DataGridViewRow row in dgvOrderItems.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    string status = Convert.ToString(
                        row.Cells[nameof(colStatus)].Value
                    );

                    if (status == "Beres")
                        continue;

                    string itemName = Convert.ToString(
                        row.Cells[nameof(colItemName)].Value
                    );

                    string remaining = Convert.ToString(
                        row.Cells[nameof(colRemaining)].Value
                    );

                    // Gambar kotak tabel
                    e.Graphics.DrawRectangle(pen, tableX, y, colNameWidth, rowHeight);
                    e.Graphics.DrawRectangle(pen, tableX + colNameWidth, y, colRemainingWidth, rowHeight);
                    e.Graphics.DrawRectangle(pen, tableX + colNameWidth + colRemainingWidth, y, colCheckWidth, rowHeight);

                    // Isi data
                    e.Graphics.DrawString(itemName, bodyFont, Brushes.Black, tableX + 5, y + 7);
                    e.Graphics.DrawString(remaining, bodyFont, Brushes.Black, tableX + colNameWidth + 5, y + 7);
                    int checkSize = 12;

                    int checkX = tableX + colNameWidth + colRemainingWidth +
                                 (colCheckWidth - checkSize) / 2;

                    int checkY = y + (rowHeight - checkSize) / 2;

                    e.Graphics.DrawRectangle(
                        pen,
                        checkX,
                        checkY,
                        checkSize,
                        checkSize
                    );
                    y += rowHeight;
                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                preview.Document = _printDocument;
                preview.Width = 1000;
                preview.Height = 700;

                preview.ShowDialog();
            }
        }
    }
}
