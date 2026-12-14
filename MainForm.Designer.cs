namespace TodoListApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel topPanel = null!;
    private Button btnAdd = null!;
    private FlowLayoutPanel flowTasksPanel = null!;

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
        topPanel = new Panel();
        btnAdd = new Button();
        flowTasksPanel = new FlowLayoutPanel();
        topPanel.SuspendLayout();
        SuspendLayout();

        topPanel.Controls.Add(btnAdd);
        topPanel.Dock = DockStyle.Top;
        topPanel.Location = new Point(0, 0);
        topPanel.Name = "topPanel";
        topPanel.Size = new Size(620, 60);
        topPanel.TabIndex = 0;

        btnAdd.Location = new Point(12, 12);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(160, 36);
        btnAdd.TabIndex = 0;
        btnAdd.Text = "+ Новая задача";
        btnAdd.UseVisualStyleBackColor = true;

        flowTasksPanel.AutoScroll = true;
        flowTasksPanel.Dock = DockStyle.Fill;
        flowTasksPanel.FlowDirection = FlowDirection.TopDown;
        flowTasksPanel.Location = new Point(0, 60);
        flowTasksPanel.Name = "flowTasksPanel";
        flowTasksPanel.Padding = new Padding(10);
        flowTasksPanel.Size = new Size(620, 420);
        flowTasksPanel.TabIndex = 1;
        flowTasksPanel.WrapContents = false;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(620, 480);
        Controls.Add(flowTasksPanel);
        Controls.Add(topPanel);
        MinimumSize = new Size(480, 350);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ToDoList";
        topPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}
