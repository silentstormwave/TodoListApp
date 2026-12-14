namespace TodoListApp.Forms;

partial class TaskEditForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblTitle = null!;
    private TextBox txtTitle = null!;
    private Label lblDescription = null!;
    private TextBox txtDescription = null!;
    private CheckBox chkHasDueDate = null!;
    private DateTimePicker dtpDueDate = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;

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
        lblTitle = new Label();
        txtTitle = new TextBox();
        lblDescription = new Label();
        txtDescription = new TextBox();
        chkHasDueDate = new CheckBox();
        dtpDueDate = new DateTimePicker();
        btnSave = new Button();
        btnCancel = new Button();
        SuspendLayout();

        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(16, 16);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(101, 15);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Название задачи:";

        txtTitle.Location = new Point(16, 36);
        txtTitle.MaxLength = 150;
        txtTitle.Name = "txtTitle";
        txtTitle.Size = new Size(368, 23);
        txtTitle.TabIndex = 1;

        lblDescription.AutoSize = true;
        lblDescription.Location = new Point(16, 70);
        lblDescription.Name = "lblDescription";
        lblDescription.Size = new Size(64, 15);
        lblDescription.TabIndex = 2;
        lblDescription.Text = "Описание:";

        txtDescription.Location = new Point(16, 90);
        txtDescription.MaxLength = 500;
        txtDescription.Multiline = true;
        txtDescription.Name = "txtDescription";
        txtDescription.ScrollBars = ScrollBars.Vertical;
        txtDescription.Size = new Size(368, 80);
        txtDescription.TabIndex = 3;

        chkHasDueDate.AutoSize = true;
        chkHasDueDate.Location = new Point(16, 184);
        chkHasDueDate.Name = "chkHasDueDate";
        chkHasDueDate.Size = new Size(176, 19);
        chkHasDueDate.TabIndex = 4;
        chkHasDueDate.Text = "Указать срок выполнения";
        chkHasDueDate.UseVisualStyleBackColor = true;

        dtpDueDate.Enabled = false;
        dtpDueDate.Location = new Point(16, 210);
        dtpDueDate.Name = "dtpDueDate";
        dtpDueDate.Size = new Size(368, 23);
        dtpDueDate.TabIndex = 5;

        btnSave.Location = new Point(208, 250);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(85, 30);
        btnSave.TabIndex = 6;
        btnSave.Text = "Сохранить";
        btnSave.UseVisualStyleBackColor = true;

        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(299, 250);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(85, 30);
        btnCancel.TabIndex = 7;
        btnCancel.Text = "Отмена";
        btnCancel.UseVisualStyleBackColor = true;

        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(400, 296);
        Controls.Add(btnCancel);
        Controls.Add(btnSave);
        Controls.Add(dtpDueDate);
        Controls.Add(chkHasDueDate);
        Controls.Add(txtDescription);
        Controls.Add(lblDescription);
        Controls.Add(txtTitle);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "TaskEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Задача";
        ResumeLayout(false);
        PerformLayout();
    }
}
