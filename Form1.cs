using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace windowsproject
{

    public partial class Form1 : Form
    {
        private AuctionContext context;
       
       


        public Auction Auction;
        public Form1()
        {
            InitializeComponent();
            
            Auction = new Auction();
            this.KeyPreview = true; // This allows the form to receive key events even if a control has focus.
            this.KeyDown += new KeyEventHandler(Form1_KeyDown); // Subscribe to the form's KeyDown event.
            this.Paint += Form1_Paint;
            ConfigureListView1();
            ConfigureListView2();
            context = new AuctionContext();
            
            listView1.MouseDown += ListView1_MouseDown;
            listView2.DragEnter += ListView2_DragEnter;
            listView2.DragDrop += ListView2_DragDrop;

        }

       

        private void ConfigureListView2()
        {
            listView2.View = View.Details;
            listView2.Columns.Add("Item", 120);
            listView2.Columns.Add("Amount", 100);
            
        }

        private void ConfigureListView1()
        {
            listView1.View=View.Details;
            listView1.Columns.Add("Name", 120);
            listView1.Columns.Add("Age", 100);
            listView1.Columns.Add("Id", 100);
        }

        private void RefreshListView1()
        {
            listView1.Items.Clear();
            if (Auction.bidders != null) // Check if bidders list is null
            {
                foreach (var bidder in Auction.bidders)
                {
                    ListViewItem item = new ListViewItem(new[] { bidder.Name, bidder.Age.ToString(), bidder.Id.ToString() });
                    listView1.Items.Add(item);//add it to the listview
                }
            }

        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            using (Form2 addf2 = new Form2())
            {
                if (addf2.ShowDialog() == DialogResult.OK)
                {
                    Auction.AddBidder(addf2.Bidder);

                    RefreshListView1();
                    Invalidate(); // Trigger repaint to update the graph
                }
            }
        }

        private void toolStripButton6_Click(object sender, EventArgs e)
        {
            using (Form3 addf3 = new Form3())
            {
                if (addf3.ShowDialog() == DialogResult.OK)
                {
                    Auction.AddOffer(addf3.Offer);
                    RefreshListView2();
                }
            }
        }

        private void RefreshListView2()
        {
            listView2.Items.Clear();
            if (Auction.offers != null) // Check if offers list is null
            {
                foreach (var offer in Auction.offers)
                {
                    ListViewItem item1 = new ListViewItem(new[] { offer.Amount.ToString(), offer.Item });
                    listView2.Items.Add(item1);//add it to the listview
                }
            }
        }

        private void bidderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Check if a bidder is selected
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a bidder to edit.");
                return;
            }

            // Get the selected bidder
            ListViewItem selectedItem = listView1.SelectedItems[0];
            string name = selectedItem.SubItems[0].Text;
            int age = int.Parse(selectedItem.SubItems[1].Text);
            int id = int.Parse(selectedItem.SubItems[2].Text);

            // Open the edit form with pre-populated data
            using (Form2 editForm = new Form2(name, age, id))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    // Update the bidder data in the Auction
                    Bidder updatedBidder = editForm.Bidder;
                    // Find and update the bidder in the Auction
                    foreach (Bidder bidder in Auction.bidders)
                    {
                        if (bidder.Id == updatedBidder.Id)
                        {
                            bidder.Name = updatedBidder.Name;
                            bidder.Age = updatedBidder.Age;
                            break;
                        }
                    }
                    RefreshListView1(); // Refresh the ListView to reflect changes
                }
            }
        }

        private void offerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Check if an offer is selected
            if (listView2.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select an offer to edit.");
                return;
            }

            // Get the selected offer
            ListViewItem selectedItem = listView2.SelectedItems[0];
            int amount = int.Parse(selectedItem.SubItems[0].Text);
            string item = selectedItem.SubItems[1].Text;

            // Open the edit form with pre-populated data
            using (Form3 editForm = new Form3(amount, item))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    // Update the offer data in the Auction
                    Offer updatedOffer = editForm.Offer;
                    // Find and update the offer in the Auction
                    foreach (Offer offer in Auction.offers)
                    {
                        if (offer.Item == updatedOffer.Item)
                        {
                            offer.Amount = updatedOffer.Amount;
                            break;
                        }
                    }
                    RefreshListView2(); // Refresh the ListView to reflect changes
                }
            }
        }

        private void bidderToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            // Check if a bidder is selected
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a bidder to delete.");
                return;
            }

            // Get the selected bidder
            ListViewItem selectedItem = listView1.SelectedItems[0];
            int id = int.Parse(selectedItem.SubItems[2].Text);

            // Find and remove the bidder from the Auction
            for (int i = 0; i < Auction.bidders.Count; i++)
            {
                if (Auction.bidders[i].Id == id)
                {
                    Auction.bidders.RemoveAt(i);
                    break;
                }
            }

            RefreshListView1(); // Refresh the ListView to reflect changes
        }

        private void offerToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            // Check if an offer is selected
            if (listView2.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select an offer to delete.");
                return;
            }

            // Get the selected offer
            ListViewItem selectedItem = listView2.SelectedItems[0];
            string item = selectedItem.SubItems[1].Text;

            // Find and remove the offer from the Auction
            for (int i = 0; i < Auction.offers.Count; i++)
            {
                if (Auction.offers[i].Item == item)
                {
                    Auction.offers.RemoveAt(i);
                    break;
                }
            }

            RefreshListView2(); // Refresh the ListView to reflect changes
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Alt && e.KeyCode == Keys.B) // Alt + B for deleting bidder
            {
                bidderToolStripMenuItem1_Click(sender, e);
            }
            else if (e.Alt && e.KeyCode == Keys.O) // Alt + O for deleting offer
            {
                offerToolStripMenuItem1_Click(sender, e);
            }
        }



        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            // Serialize the list of bidders
            SerializeBidders("bidders_data.bin", Auction.bidders);
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            // Deserialize the list of bidders
            List<Bidder> bidders = DeserializeBidders("bidders_data.bin");
            if (bidders != null)
            {
                // Do something with the deserialized list of bidders
            }
        }

        private void SerializeBidders(string filePath, List<Bidder> bidders)
        {
            try
            {
                // Create a FileStream to write the serialized data to the file
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    // Create a BinaryFormatter
                    BinaryFormatter formatter = new BinaryFormatter();
                    // Serialize the list of bidders to the FileStream
                    formatter.Serialize(fs, bidders);
                }
                MessageBox.Show("List of bidders has been serialized successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error occurred during serialization: " + ex.Message);
            }
        }

        private List<Bidder> DeserializeBidders(string filePath)
        {
            List<Bidder> bidders = null;
            try
            {
                // Check if the file exists
                if (File.Exists(filePath))
                {
                    // Create a FileStream to read the serialized data from the file
                    using (FileStream fs = new FileStream(filePath, FileMode.Open))
                    {
                        // Create a BinaryFormatter
                        BinaryFormatter formatter = new BinaryFormatter();
                        // Deserialize the data from the FileStream and cast it to List<Bidder>
                        bidders = (List<Bidder>)formatter.Deserialize(fs);
                    }
                    MessageBox.Show("List of bidders has been deserialized successfully.");
                }
                else
                {
                    MessageBox.Show("File does not exist.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error occurred during deserialization: " + ex.Message);
            }
            return bidders;
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            // Collect data for the report
            string reportData = GenerateReport();

            // Prompt the user to choose the file path and name for the exported text file
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt";
            saveFileDialog.Title = "Export Report";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = saveFileDialog.FileName;

                try
                {
                    // Write the report data to the chosen file
                    File.WriteAllText(filePath, reportData);
                    MessageBox.Show("Report has been exported successfully.", "Export Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error occurred while exporting the report: " + ex.Message, "Export Report", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string GenerateReport()
        {
            // Generate the report data
            StringBuilder report = new StringBuilder();
            report.AppendLine("Auction Report");
            report.AppendLine("--------------");
            report.AppendLine("Bidders:");
            if (Auction.bidders != null)
            {
                foreach (var bidder in Auction.bidders)
                {
                    report.AppendLine($"Name: {bidder.Name}, Age: {bidder.Age}, ID: {bidder.Id}");
                }
            }
            else
            {
                report.AppendLine("No bidders found.");
            }

            report.AppendLine();
            report.AppendLine("Offers:");
            if (Auction.offers != null)
            {
                foreach (var offer in Auction.offers)
                {
                    report.AppendLine($"Item: {offer.Item}, Amount: {offer.Amount}");
                }
            }
            else
            {
                report.AppendLine("No offers found.");
            }

            return report.ToString();
        }


        private PrintDocument printDocument = new PrintDocument();
        private PrintPreviewDialog printPreviewDialog = new PrintPreviewDialog();

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            // Set up print document
            printDocument.PrintPage += PrintDocument_PrintPage;

            // Set up print preview dialog
            printPreviewDialog.Document = printDocument;

            // Show print preview dialog
            printPreviewDialog.ShowDialog();
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Prepare the content to print
            string content = PreparePrintContent();

            // Set up printing parameters
            Font printFont = new Font("Arial", 12);
            Brush brush = new SolidBrush(Color.Black);
            RectangleF marginBounds = e.MarginBounds;
            PointF drawPosition = new PointF(marginBounds.Left, marginBounds.Top);

            // Print the content
            e.Graphics.DrawString(content, printFont, brush, drawPosition);
        }

        private string PreparePrintContent()
        {
            // Generate the content to print
            // This method should prepare the content you want to print

            // For example, let's say you want to print information about bidders
            string content = "Bidder Information\n\n";
            if (Auction.bidders != null)
            {
                foreach (var bidder in Auction.bidders)
                {
                    content += $"Name: {bidder.Name}, Age: {bidder.Age}, ID: {bidder.Id}\n";
                }
            }
            else
            {
                content += "No bidders found.";
            }

            return content;
        }

        private List<Bidder> bidders = new List<Bidder>();
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            // Clear the graphics surface
            e.Graphics.Clear(Color.White);

            // Define parameters for drawing the graph
            int barWidth = 20; // Width of each bar
            int barMargin = 10; // Margin between bars
            int startX = barMargin; // Starting X coordinate for drawing the first bar
            int startY = ClientSize.Height - 50; // Starting Y coordinate for drawing bars
            Brush barBrush = Brushes.Blue; // Brush for drawing bars

            // Draw bars for each bidder's age
            if (Auction.bidders != null)
            {
                foreach (Bidder bidder in Auction.bidders)
                {
                    int barHeight = bidder.Age; // Height of the bar based on the bidder's age
                    Rectangle barRect = new Rectangle(startX, startY - barHeight, barWidth, barHeight);
                    e.Graphics.FillRectangle(barBrush, barRect);
                    startX += barWidth + barMargin; // Move to the next position for the next bar
                }
            }
            else
            {
                // No bidders found, display a message
                e.Graphics.DrawString("No bidders found.", Font, Brushes.Black, new PointF(10, 10));
            }
        }

        // Method to add a new bidder with the specified age
        private void AddBidder(int age)
        {
            bidders.Add(new Bidder("", age, 0));
            Invalidate(); // Trigger repaint to update the chart
           
        }

        // Add a bidder to the database
        private void AddBidderfordataset(Bidder bidder)
        {
            context.Bidders.Add(bidder);
            context.SaveChanges();
        }

        // Add a bid to the database
        private void AddBid(Bid bid)
        {
            context.Bids.Add(bid);
            context.SaveChanges();
        }

        // Update a bidder in the database
        private void UpdateBidder(Bidder bidder)
        {
            context.Entry(bidder).State = EntityState.Modified;
            context.SaveChanges();
        }

        // Update a bid in the database
        private void UpdateBid(Bid bid)
        {
            context.Entry(bid).State = EntityState.Modified;
            context.SaveChanges();
        }

        // Delete a bidder from the database
        private void DeleteBidder(Bidder bidder)
        {
            context.Bidders.Remove(bidder);
            context.SaveChanges();
        }

        // Delete a bid from the database
        private void DeleteBid(Bid bid)
        {
            context.Bids.Remove(bid);
            context.SaveChanges();
        }

        private void ListView1_MouseDown(object sender, MouseEventArgs e)
        {
            // Start drag operation when the mouse button is pressed
            if (e.Button == MouseButtons.Left)
            {
                if (listView1.SelectedItems.Count > 0)
                {
                    listView1.DoDragDrop(listView1.SelectedItems[0].Text, DragDropEffects.Move);
                }
            }

        }

        private void ListView2_DragEnter(object sender, DragEventArgs e)
        {
            // Check if the data format is supported
            if (e.Data.GetDataPresent(DataFormats.Text))
            {
                e.Effect = DragDropEffects.Move;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }

        }

        private void ListView2_DragDrop(object sender, DragEventArgs e)
        {
            // Extract the dropped data and process it
            string droppedData = (string)e.Data.GetData(DataFormats.Text);

            // Process the dropped data by removing it from listView1
            ListViewItem itemToRemove = listView1.SelectedItems[0];
            listView1.Items.Remove(itemToRemove);
        }
    }


}
