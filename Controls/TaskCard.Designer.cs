namespace TodoListApp.Controls;

partial class TaskCard
{
    private System.ComponentModel.IContainer? components = null;
    private CheckBox chkCompleted = null!;
    private Label lblTitle = null!;
    private Label lblDescription = null!;
    private Label lblDueDate = null!;
    private Button btnEdit = null!;
    private Button btnDelete = null!;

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
        chkCompleted = new CheckBox();
        lblTitle = new Label();
        lblDescription = new Label();
        lblDueDate = new Label();
        btnEdit = new Button();
        btnDelete = new Button();
        SuspendLayout();

        chkCompleted.AutoSize = true;
        chkCompleted.Location = new Point(12, 34);
        chkCompleted.Name = "chkCompleted";
        chkCompleted.Size = new Size(15, 14);
        chkCompleted.TabIndex = 0;
        chkCompleted.UseVisualStyleBackColor = true;

        lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTitle.AutoEllipsis = true;
        lblTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTitle.Location = new Point(40, 10);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(328, 22);
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Заголовок задачи";

        lblDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblDescription.AutoEllipsis = true;
        lblDescription.Font = new Font("Segoe UI", 9F);
        lblDescription.ForeColor = Color.Gray;
        lblDescription.Location = new Point(40, 35);
        lblDescription.Name = "lblDescription";
        lblDescription.Size = new Size(328, 18);
        lblDescription.TabIndex = 2;
        lblDescription.Text = "Краткое описание задачи";

        lblDueDate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblDueDate.AutoEllipsis = true;
        lblDueDate.Font = new Font("Segoe UI", 8.5F);
        lblDueDate.ForeColor = Color.DarkBlue;
        lblDueDate.Location = new Point(40, 57);
        lblDueDate.Name = "lblDueDate";
        lblDueDate.Size = new Size(328, 18);
        lblDueDate.TabIndex = 3;
        lblDueDate.Text = "Срок";

        btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnEdit.Location = new Point(376, 27);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(84, 30);
        btnEdit.TabIndex = 4;
        btnEdit.Text = "Изменить";
        btnEdit.UseVisualStyleBackColor = true;

        btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDelete.Location = new Point(466, 27);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(84, 30);
        btnDelete.TabIndex = 5;
        btnDelete.Text = "Удалить";
        btnDelete.UseVisualStyleBackColor = true;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        BorderStyle = BorderStyle.FixedSingle;
        Controls.Add(btnDelete);
        Controls.Add(btnEdit);
        Controls.Add(lblDueDate);
        Controls.Add(lblDescription);
        Controls.Add(lblTitle);
        Controls.Add(chkCompleted);
        Name = "TaskCard";
        Size = new Size(560, 85);
        ResumeLayout(false);
        PerformLayout();
    }
}
