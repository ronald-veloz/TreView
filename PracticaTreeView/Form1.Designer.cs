namespace PracticaTreeView;

partial class Form1
{
    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        tvAsignaturas = new TreeView();
        lblNombre = new Label();
        txtAsignatura = new TextBox();
        btnAgregar = new Button();
        btnExpandir = new Button();
        btnContraer = new Button();
        lblSeleccion = new Label();
        btnAgregarRaiz = new Button();
        SuspendLayout();
        // 
        // tvAsignaturas
        // 
        tvAsignaturas.HideSelection = false;
        tvAsignaturas.Location = new Point(16, 16);
        tvAsignaturas.Name = "tvAsignaturas";
        tvAsignaturas.Size = new Size(240, 230);
        tvAsignaturas.TabIndex = 0;
        tvAsignaturas.AfterSelect += tvAsignaturas_AfterSelect;
        // 
        // lblNombre
        // 
        lblNombre.Location = new Point(274, 17);
        lblNombre.Name = "lblNombre";
        lblNombre.Size = new Size(204, 23);
        lblNombre.TabIndex = 1;
        lblNombre.Text = "Nombre del elemento";
        // 
        // txtAsignatura
        // 
        txtAsignatura.Location = new Point(274, 42);
        txtAsignatura.Name = "txtAsignatura";
        txtAsignatura.Size = new Size(204, 23);
        txtAsignatura.TabIndex = 2;
        // 
        // btnAgregar
        // 
        btnAgregar.Location = new Point(274, 85);
        btnAgregar.Name = "btnAgregar";
        btnAgregar.Size = new Size(204, 31);
        btnAgregar.TabIndex = 3;
        btnAgregar.Text = "Agregar";
        btnAgregar.UseVisualStyleBackColor = true;
        btnAgregar.Click += btnAgregar_Click;
        // 
        // btnExpandir
        // 
        btnExpandir.Location = new Point(274, 126);
        btnExpandir.Name = "btnExpandir";
        btnExpandir.Size = new Size(99, 31);
        btnExpandir.TabIndex = 4;
        btnExpandir.Text = "Expandir";
        btnExpandir.UseVisualStyleBackColor = true;
        btnExpandir.Click += btnExpandir_Click;
        // 
        // btnContraer
        // 
        btnContraer.Location = new Point(379, 126);
        btnContraer.Name = "btnContraer";
        btnContraer.Size = new Size(99, 31);
        btnContraer.TabIndex = 5;
        btnContraer.Text = "Contraer";
        btnContraer.UseVisualStyleBackColor = true;
        btnContraer.Click += btnContraer_Click;
        // 
        // lblSeleccion
        // 
        lblSeleccion.AutoEllipsis = true;
        lblSeleccion.Location = new Point(16, 266);
        lblSeleccion.Name = "lblSeleccion";
        lblSeleccion.Size = new Size(462, 23);
        lblSeleccion.TabIndex = 6;
        lblSeleccion.Text = "Elemento seleccionado: (ninguno)";
        // 
        // btnAgregarRaiz
        // 
        btnAgregarRaiz.Location = new Point(274, 163);
        btnAgregarRaiz.Name = "btnAgregarRaiz";
        btnAgregarRaiz.Size = new Size(204, 28);
        btnAgregarRaiz.TabIndex = 7;
        btnAgregarRaiz.Text = "Agregar Raiz";
        btnAgregarRaiz.UseVisualStyleBackColor = true;
        btnAgregarRaiz.Click += btnAgregarRaiz_Click;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(494, 320);
        Controls.Add(btnAgregarRaiz);
        Controls.Add(tvAsignaturas);
        Controls.Add(lblNombre);
        Controls.Add(txtAsignatura);
        Controls.Add(btnAgregar);
        Controls.Add(btnExpandir);
        Controls.Add(btnContraer);
        Controls.Add(lblSeleccion);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Organizador de asignaturas";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TreeView tvAsignaturas;
    private Label lblNombre;
    private TextBox txtAsignatura;
    private Button btnAgregar;
    private Button btnExpandir;
    private Button btnContraer;
    private Label lblSeleccion;
    private Button btnAgregarRaiz;
}
