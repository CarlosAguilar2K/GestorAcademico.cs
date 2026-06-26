namespace GestorAcademico.cs
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnEstudiantes = new System.Windows.Forms.Button();
            this.btnCursos = new System.Windows.Forms.Button();
            this.btnEvaluaciones = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnEstudiantes
            // 
            this.btnEstudiantes.Location = new System.Drawing.Point(443, 141);
            this.btnEstudiantes.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnEstudiantes.Name = "btnEstudiantes";
            this.btnEstudiantes.Size = new System.Drawing.Size(422, 44);
            this.btnEstudiantes.TabIndex = 0;
            this.btnEstudiantes.Text = "Gestionar Estudiantes";
            this.btnEstudiantes.UseVisualStyleBackColor = true;
            this.btnEstudiantes.Click += new System.EventHandler(this.btnEstudiantes_Click);
            // 
            // btnCursos
            // 
            this.btnCursos.Location = new System.Drawing.Point(443, 251);
            this.btnCursos.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnCursos.Name = "btnCursos";
            this.btnCursos.Size = new System.Drawing.Size(422, 44);
            this.btnCursos.TabIndex = 1;
            this.btnCursos.Text = "Gestionar Cursos";
            this.btnCursos.UseVisualStyleBackColor = true;
            // 
            // btnEvaluaciones
            // 
            this.btnEvaluaciones.Location = new System.Drawing.Point(443, 352);
            this.btnEvaluaciones.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnEvaluaciones.Name = "btnEvaluaciones";
            this.btnEvaluaciones.Size = new System.Drawing.Size(422, 44);
            this.btnEvaluaciones.TabIndex = 2;
            this.btnEvaluaciones.Text = "Gestionar Evaluaciones";
            this.btnEvaluaciones.UseVisualStyleBackColor = true;
            // 
            // frmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1600, 865);
            this.Controls.Add(this.btnEvaluaciones);
            this.Controls.Add(this.btnCursos);
            this.Controls.Add(this.btnEstudiantes);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "frmPrincipal";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnEstudiantes;
        private System.Windows.Forms.Button btnCursos;
        private System.Windows.Forms.Button btnEvaluaciones;
    }
}

