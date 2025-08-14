namespace EncapsulationSamples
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
            labelColorResult = new Label();
            textBoxColorValue = new TextBox();
            ButtonSetColor = new Button();
            SuspendLayout();
            // 
            // labelColorResult
            // 
            labelColorResult.AutoSize = true;
            labelColorResult.Location = new Point(24, 41);
            labelColorResult.Name = "labelColorResult";
            labelColorResult.Size = new Size(76, 20);
            labelColorResult.TabIndex = 0;
            labelColorResult.Text = "設定した色";
            // 
            // textBoxColorValue
            // 
            textBoxColorValue.Location = new Point(141, 38);
            textBoxColorValue.Name = "textBoxColorValue";
            textBoxColorValue.Size = new Size(125, 27);
            textBoxColorValue.TabIndex = 1;
            textBoxColorValue.Text = "Black";
            // 
            // ButtonSetColor
            // 
            ButtonSetColor.Location = new Point(315, 40);
            ButtonSetColor.Name = "ButtonSetColor";
            ButtonSetColor.Size = new Size(111, 29);
            ButtonSetColor.TabIndex = 2;
            ButtonSetColor.Text = "色を設定する";
            ButtonSetColor.UseVisualStyleBackColor = true;
            ButtonSetColor.Click += ButtonSetColor_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(466, 101);
            Controls.Add(ButtonSetColor);
            Controls.Add(textBoxColorValue);
            Controls.Add(labelColorResult);
            Name = "Form1";
            Text = "文字で色設定";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelColorResult;
        private TextBox textBoxColorValue;
        private Button ButtonSetColor;
    }
}
