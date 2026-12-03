using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyThietBi
{
    public partial class frmDeviceManager : Form
    {
        private BindingList<Device> _deviceList;
        private BindingSource _bindingSource;
        private ErrorProvider _errorProvider;
        private int _nextIdNumber = 1;

        public frmDeviceManager()
        {
            InitializeComponent();

            // Khởi tạo dữ liệu, BindingSource và ErrorProvider
            _deviceList = new BindingList<Device>();
            _bindingSource = new BindingSource();
            _errorProvider = new ErrorProvider
            {
                ContainerControl = this,
                BlinkStyle = ErrorBlinkStyle.NeverBlink
            };

            // Cấu hình cột thủ công cho DataGridView bằng code
            SetupDataGridView();

            // Nạp dữ liệu mẫu & Thiết lập Data Binding 2 chiều
            LoadSampleData();
            SetupDataBinding();

            // Đăng ký sự kiện cho các nút và DataGridView
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            dgvDevices.CellClick += dgvDevices_CellClick;
            _bindingSource.CurrentChanged += _bindingSource_CurrentChanged;

            // Khi Form vừa mở lên, đặt trạng thái sẵn sàng nhập mới
            this.Load += (s, e) => ClearForm();
        }

        // =============================================================
        // 1. CẤU HÌNH CỘT THỦ CÔNG CHO DATAGRIDVIEW BẰNG CODE
        // =============================================================
        private void SetupDataGridView()
        {
            dgvDevices.AutoGenerateColumns = false;
            dgvDevices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDevices.MultiSelect = false;
            dgvDevices.ReadOnly = true;
            dgvDevices.AllowUserToAddRows = false;
            dgvDevices.AllowUserToDeleteRows = false;
            dgvDevices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDevices.RowHeadersVisible = false;

            dgvDevices.Columns.Clear();

            // Cột 1: Mã thiết bị (15%)
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDeviceId",
                HeaderText = "Mã thiết bị",
                DataPropertyName = "DeviceId",
                FillWeight = 15
            });

            // Cột 2: Tên thiết bị (30%)
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDeviceName",
                HeaderText = "Tên thiết bị",
                DataPropertyName = "DeviceName",
                FillWeight = 30
            });

            // Cột 3: Loại thiết bị (20%)
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCategory",
                HeaderText = "Loại thiết bị",
                DataPropertyName = "Category",
                FillWeight = 20
            });

            // Cột 4: Đơn giá (20% - Định dạng tiền tệ, căn phải)
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                HeaderText = "Đơn giá",
                DataPropertyName = "Price",
                FillWeight = 20,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "#,##0 VNĐ",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            // Cột 5: Số lượng tồn (15% - Căn phải)
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                HeaderText = "Số lượng tồn",
                DataPropertyName = "Quantity",
                FillWeight = 15,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
        }

        private void LoadSampleData()
        {
            _deviceList.Add(new Device { DeviceId = GenerateNextId(), DeviceName = "iPhone 15 Pro", Category = "Điện thoại", Price = 27990000, Quantity = 15 });
            _deviceList.Add(new Device { DeviceId = GenerateNextId(), DeviceName = "MacBook Air M3", Category = "Laptop", Price = 26500000, Quantity = 8 });
            _deviceList.Add(new Device { DeviceId = GenerateNextId(), DeviceName = "AirPods Pro 2", Category = "Tai nghe & Loa", Price = 5490000, Quantity = 30 });
        }

        private void SetupDataBinding()
        {
            // Ràng buộc BindingList vào BindingSource, rồi gắn vào DataGridView
            _bindingSource.DataSource = _deviceList;
            dgvDevices.DataSource = _bindingSource;

            // Ràng buộc các Control nhập liệu với BindingSource
            txtDeviceId.DataBindings.Add("Text", _bindingSource, "DeviceId", true, DataSourceUpdateMode.Never);
            txtDeviceName.DataBindings.Add("Text", _bindingSource, "DeviceName", true, DataSourceUpdateMode.Never);
            cboCategory.DataBindings.Add("SelectedItem", _bindingSource, "Category", true, DataSourceUpdateMode.Never);
            txtPrice.DataBindings.Add("Text", _bindingSource, "Price", true, DataSourceUpdateMode.Never, "", "0.##");
            numQuantity.DataBindings.Add("Value", _bindingSource, "Quantity", true, DataSourceUpdateMode.Never);
        }

        // =============================================================
        // 2. KIỂM TRA DỮ LIỆU ĐẦU VÀO (VALIDATION + ERRORPROVIDER)
        // =============================================================
        private bool ValidateInput(out decimal validPrice)
        {
            _errorProvider.Clear();
            bool isValid = true;
            validPrice = 0;

            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                _errorProvider.SetError(txtDeviceName, "Tên thiết bị không được để trống!");
                isValid = false;
            }

            if (cboCategory.SelectedIndex < 0 || cboCategory.SelectedItem == null)
            {
                _errorProvider.SetError(cboCategory, "Vui lòng chọn loại thiết bị!");
                isValid = false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out validPrice) || validPrice < 0)
            {
                _errorProvider.SetError(txtPrice, "Đơn giá phải là số hợp lệ và lớn hơn hoặc bằng 0!");
                isValid = false;
            }

            return isValid;
        }

        // =============================================================
        // 3. ĐỒNG BỘ DATA BINDING 2 CHIỀU & CÁC CHỨC NĂNG CRUD
        // =============================================================
        private void _bindingSource_CurrentChanged(object sender, EventArgs e)
        {
            _errorProvider.Clear();
        }

        // Click vào bất kỳ dòng nào trên bảng -> đọc lại dữ liệu từ BindingSource đổ lên các Control
        private void dgvDevices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && _bindingSource.Current != null)
            {
                _errorProvider.Clear();
                RefreshBoundControls();
            }
        }

        private void RefreshBoundControls()
        {
            Control[] boundControls = { txtDeviceId, txtDeviceName, cboCategory, txtPrice, numQuantity };
            foreach (Control ctrl in boundControls)
            {
                foreach (Binding binding in ctrl.DataBindings)
                {
                    binding.ReadValue();
                }
            }
        }

        // Nút THÊM MỚI
        private void btnAdd_Click(object sender, EventArgs e)
        {
            decimal price;
            if (!ValidateInput(out price))
                return;

            // Đảm bảo mã mới không trùng mã đã có
            string deviceId = txtDeviceId.Text.Trim();
            if (string.IsNullOrEmpty(deviceId) || _deviceList.Any(d => d.DeviceId == deviceId))
            {
                deviceId = GenerateNextId();
            }

            Device newDevice = new Device
            {
                DeviceId = deviceId,
                DeviceName = txtDeviceName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value
            };

            // Thêm vào BindingList -> Tự động hiển thị ngay lên DataGridView
            _deviceList.Add(newDevice);

            MessageBox.Show("Thêm thiết bị mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
        }

        // Nút CẬP NHẬT
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Device target = _deviceList.FirstOrDefault(d => d.DeviceId == txtDeviceId.Text.Trim());
            if (target == null)
            {
                MessageBox.Show("Vui lòng chọn một thiết bị trên bảng để cập nhật!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal price;
            if (!ValidateInput(out price))
                return;

            // Sửa thuộc tính -> INotifyPropertyChanged tự động đồng bộ xuống danh sách & Grid
            target.DeviceName = txtDeviceName.Text.Trim();
            target.Category = cboCategory.SelectedItem.ToString();
            target.Price = price;
            target.Quantity = (int)numQuantity.Value;

            MessageBox.Show("Cập nhật thông tin thiết bị thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Nút XÓA
        private void btnDelete_Click(object sender, EventArgs e)
        {
            Device target = _deviceList.FirstOrDefault(d => d.DeviceId == txtDeviceId.Text.Trim());
            if (target == null)
            {
                MessageBox.Show("Vui lòng chọn một thiết bị trên bảng để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                string.Format("Bạn có chắc chắn muốn xóa thiết bị '{0}' ({1}) không?", target.DeviceName, target.DeviceId),
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _deviceList.Remove(target);
                ClearForm();
            }
        }

        // Nút LÀM MỚI / HỦY
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // =============================================================
        // 4. HÀM HỖ TRỢ SINH MÃ & LÀM MỚI FORM
        // =============================================================
        private string GenerateNextId()
        {
            string id;
            do
            {
                id = string.Format("TB{0:D3}", _nextIdNumber);
                _nextIdNumber++;
            } while (_deviceList.Any(d => d.DeviceId == id));

            return id;
        }

        private void ClearForm()
        {
            _errorProvider.Clear();
            dgvDevices.ClearSelection();

            int previewNum = _nextIdNumber;
            while (_deviceList.Any(d => d.DeviceId == string.Format("TB{0:D3}", previewNum)))
            {
                previewNum++;
            }

            txtDeviceId.Text = string.Format("TB{0:D3}", previewNum);
            txtDeviceName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;
            txtDeviceName.Focus();
        }
    }
}