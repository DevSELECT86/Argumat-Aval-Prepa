namespace Argumat_Aval_Prépa
{
    partial class Form1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.infodossier = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.ouvrirdossier = new System.Windows.Forms.Button();
            this.Info = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dispatcher = new System.Windows.Forms.Button();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.BiblioAdresse = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // infodossier
            // 
            this.infodossier.AutoSize = true;
            this.infodossier.Location = new System.Drawing.Point(283, 41);
            this.infodossier.Name = "infodossier";
            this.infodossier.Size = new System.Drawing.Size(64, 13);
            this.infodossier.TabIndex = 15;
            this.infodossier.Text = "en attente...";
            this.infodossier.Click += new System.EventHandler(this.infodossier_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(16, 13);
            this.label2.TabIndex = 14;
            this.label2.Text = "1-";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // ouvrirdossier
            // 
            this.ouvrirdossier.Location = new System.Drawing.Point(29, 36);
            this.ouvrirdossier.Name = "ouvrirdossier";
            this.ouvrirdossier.Size = new System.Drawing.Size(246, 23);
            this.ouvrirdossier.TabIndex = 13;
            this.ouvrirdossier.Text = "Dossier contenant les fichiers (tag, dwg, xls...)";
            this.ouvrirdossier.UseVisualStyleBackColor = true;
            this.ouvrirdossier.Click += new System.EventHandler(this.ouvrirdossier_Click);
            // 
            // Info
            // 
            this.Info.AutoSize = true;
            this.Info.Location = new System.Drawing.Point(283, 70);
            this.Info.Name = "Info";
            this.Info.Size = new System.Drawing.Size(64, 13);
            this.Info.TabIndex = 18;
            this.Info.Text = "en attente...";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(16, 13);
            this.label3.TabIndex = 17;
            this.label3.Text = "2-";
            // 
            // dispatcher
            // 
            this.dispatcher.Enabled = false;
            this.dispatcher.Location = new System.Drawing.Point(29, 65);
            this.dispatcher.Name = "dispatcher";
            this.dispatcher.Size = new System.Drawing.Size(246, 23);
            this.dispatcher.TabIndex = 16;
            this.dispatcher.Text = "Copier tous les fichiers en bibliothèque";
            this.dispatcher.UseVisualStyleBackColor = true;
            this.dispatcher.Click += new System.EventHandler(this.dispatcher_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Monotype Corsiva", 12F, System.Drawing.FontStyle.Italic);
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(485, 92);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(233, 18);
            this.label4.TabIndex = 19;
            this.label4.Text = "Par Romu pour Steco Ind. octobre 2025";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(26, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 13);
            this.label1.TabIndex = 20;
            this.label1.Text = "Adresse de la bibliothèque :";
            // 
            // BiblioAdresse
            // 
            this.BiblioAdresse.Location = new System.Drawing.Point(173, 8);
            this.BiblioAdresse.Name = "BiblioAdresse";
            this.BiblioAdresse.Size = new System.Drawing.Size(545, 20);
            this.BiblioAdresse.TabIndex = 21;
            this.BiblioAdresse.Text = "O:\\3_Standards_Clients\\Argumat\\Bibliotheque";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(730, 116);
            this.Controls.Add(this.BiblioAdresse);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.Info);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dispatcher);
            this.Controls.Add(this.infodossier);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.ouvrirdossier);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Argumat Aval Prépa v1.7";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label infodossier;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button ouvrirdossier;
        private System.Windows.Forms.Label Info;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button dispatcher;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox BiblioAdresse;
    }
}

