using System.Security.Cryptography;
using System.Text;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services;

public static class PublicDomainBookProvisioner
{
    public static async Task SeedDigitalBooksAsync(
        ApplicationDbContext db,
        DigitalDocumentService documents,
        string? adminUserId,
        CancellationToken cancellationToken = default)
    {
        var sampleTitles = new[]
        {
            new
            {
                Title = "The Art of War",
                Author = "Sun Tzu (Translated by Lionel Giles)",
                Category = "History & Philosophy",
                Isbn = "9781599869773",
                Year = 1910,
                Publisher = "Open Archive Editions",
                Description = "An ancient Chinese military treatise dating from the 5th century BC, widely translated and distributed under public domain.",
                FileName = "Art_of_War_Public_Domain.pdf",
                Pages = new[]
                {
                    ("THE ART OF WAR", "Sun Tzu - Lionel Giles Translation", "Chapter I: Laying Plans\n1. The art of war is of vital importance to the State.\n2. It is a matter of life and death, a road either to safety or to ruin.\n3. Hence it is a subject of inquiry which can on no account be neglected."),
                    ("CHAPTER II: WAGING WAR", "Sun Tzu", "1. In operations of war, where there are in the field swift chariots and heavy armor, the expenditure at home and front amounts to thousands of silver daily.\n2. In war, let your great object be victory, not lengthy campaigns."),
                    ("CHAPTER III: ATTACK BY STRATAGEM", "Sun Tzu", "1. To fight and conquer in all battles is not supreme excellence; supreme excellence consists in breaking the enemy's resistance without fighting.\n2. The highest form of generalship is to balk the enemy's plans."),
                    ("CHAPTER IV: TACTICAL DISPOSITIONS", "Sun Tzu", "1. The good fighters of old first put themselves beyond the possibility of defeat, and then waited for an opportunity of defeating the enemy.\n2. Security against defeat lies in our own hands."),
                    ("CHAPTER V: ENERGY & TIMING", "Sun Tzu", "1. The control of a large force is the same principle as the control of a few men: it is merely a question of dividing up their numbers.\n2. Quality and discipline define the foundation of strategic success.")
                }
            },
            new
            {
                Title = "Frankenstein; or, The Modern Prometheus",
                Author = "Mary Wollstonecraft Shelley",
                Category = "Literature & Fiction",
                Isbn = "9780141439471",
                Year = 1818,
                Publisher = "Lackington, Hughes, Harding, Mavor & Jones",
                Description = "A foundational Gothic science fiction masterpiece exploring creation, ambition, ethics, and the human condition. In the public domain worldwide.",
                FileName = "Frankenstein_Public_Domain.pdf",
                Pages = new[]
                {
                    ("FRANKENSTEIN", "Mary Wollstonecraft Shelley", "Letter I: To Mrs. Saville, England.\nSt. Petersburgh, Dec. 11th, 17--.\nYou will rejoice to hear that no disaster has accompanied the commencement of an enterprise which you have regarded with such evil forebodings."),
                    ("LETTER II & III: THE ARCTIC VOYAGE", "Mary Shelley", "How slowly the time passes here, encompassed as I am by frost and snow! Yet a second step is taken towards my enterprise.\nI have hired a vessel, and am occupied in collecting sailors."),
                    ("CHAPTER I: GENEVESE RECOLLECTIONS", "Mary Shelley", "I am by birth a Genevese, and my family is one of the most distinguished of that republic. My ancestors had been for many years counselors and syndics.\nMy father filled several public situations with honor."),
                    ("CHAPTER II: NATURAL PHILOSOPHY", "Mary Shelley", "When I had attained the age of seventeen, my parents resolved that I should become a student at the university of Ingolstadt.\nMy life had hitherto been remarkably secluded and domestic."),
                    ("CHAPTER IV: THE SPARK OF LIFE", "Mary Shelley", "It was on a dreary night of November that I beheld the accomplishment of my toils.\nWith an anxiety that almost amounted to agony, I collected the instruments of life around me, that I might infuse a spark of being into the lifeless thing.")
                }
            },
            new
            {
                Title = "The Time Machine",
                Author = "H. G. Wells",
                Category = "Science & Technology",
                Isbn = "9780451528551",
                Year = 1895,
                Publisher = "William Heinemann",
                Description = "The seminal science fiction novella that introduced the concept of time travel via an engineered apparatus. In the public domain.",
                FileName = "The_Time_Machine_Public_Domain.pdf",
                Pages = new[]
                {
                    ("THE TIME MACHINE", "H. G. Wells", "Chapter I: The Fourth Dimension\nThe Time Traveller was expounding a recondite matter to us. His grey eyes shone and twinkled, and his usually pale face was flushed and animated.\nThe fire burnt brightly, and the soft radiance of incandescent lights fell upon our glasses."),
                    ("CHAPTER II: THE DEMONSTRATION", "H. G. Wells", "The thing the Time Traveller held in his hand was a glittering metallic framework, scarcely larger than a small clock, and very delicately made.\nThere was ivory in it, and some transparent crystalline substance."),
                    ("CHAPTER III: THE TRAVELLER RETURNS", "H. G. Wells", "I told some of you last Thursday of my principles concerning the time dimensions. Here is the apparatus full sized.\nUpon that machine I intend to explore the future of our civilization."),
                    ("CHAPTER IV: THE YEAR 802,701", "H. G. Wells", "In another moment we were standing together upon a grassy knoll, looking out over the magnificent verdant landscape of the distant future.\nPeaceful human creatures, delicate and graceful, gathered around me with gentle curiosity.")
                }
            }
        };

        foreach (var item in sampleTitles)
        {
            var book = await db.Books
                .Include(b => b.DigitalEdition)
                .FirstOrDefaultAsync(b => b.Title == item.Title, cancellationToken);

            if (book is null)
            {
                book = new Book
                {
                    Title = item.Title,
                    Author = item.Author,
                    Category = item.Category,
                    Isbn = item.Isbn,
                    PublicationYear = item.Year,
                    Publisher = item.Publisher,
                    Description = item.Description,
                    TotalQuantity = 5,
                    AvailableQuantity = 5,
                    IsActive = true
                };
                db.Books.Add(book);
                await db.SaveChangesAsync(cancellationToken);
            }

            var storageDir = Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "DigitalLibrary");
            if (!Directory.Exists(storageDir)) Directory.CreateDirectory(storageDir);

            if (book.DigitalEdition is null || !File.Exists(Path.Combine(storageDir, book.DigitalEdition.StorageFileName)))
            {
                var pdfBytes = GenerateValidPdf(item.Pages);
                using var ms = new MemoryStream(pdfBytes);
                var meta = await documents.SaveDocumentStreamAsync(ms, item.FileName, cancellationToken);

                if (book.DigitalEdition is null)
                {
                    var digital = new DigitalBook
                    {
                        BookId = book.Id,
                        StorageFileName = meta.StorageFileName,
                        OriginalFileName = meta.OriginalFileName,
                        FileSizeBytes = meta.FileSizeBytes,
                        PageCount = meta.PageCount,
                        DocumentVersion = 1,
                        IsDigitalAvailable = true,
                        UploadedAtUtc = DateTime.UtcNow,
                        UploadedByUserId = adminUserId,
                        ChecksumSha256 = meta.ChecksumSha256
                    };
                    db.DigitalBooks.Add(digital);
                }
                else
                {
                    book.DigitalEdition.StorageFileName = meta.StorageFileName;
                    book.DigitalEdition.OriginalFileName = meta.OriginalFileName;
                    book.DigitalEdition.FileSizeBytes = meta.FileSizeBytes;
                    book.DigitalEdition.PageCount = meta.PageCount;
                    book.DigitalEdition.ChecksumSha256 = meta.ChecksumSha256;
                    book.DigitalEdition.IsDigitalAvailable = true;
                }
                await db.SaveChangesAsync(cancellationToken);
            }
        }
    }

    public static byte[] GenerateValidPdf((string Title, string Subtitle, string Body)[] pages)
    {
        var sb = new StringBuilder();
        var objects = new List<string>();
        int pageCount = pages.Length;

        // 1 0 obj: Catalog
        objects.Add("<< /Type /Catalog /Pages 2 0 R >>");

        // 2 0 obj: Pages
        var kids = string.Join(" ", Enumerable.Range(3, pageCount).Select(i => $"{i} 0 R"));
        objects.Add($"<< /Type /Pages /Kids [{kids}] /Count {pageCount} >>");

        // Page objects start at 3
        int fontObjIndex = 3 + pageCount;
        int contentObjStartIndex = fontObjIndex + 1;

        for (int i = 0; i < pageCount; i++)
        {
            int contentObjNum = contentObjStartIndex + i;
            objects.Add($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 {fontObjIndex} 0 R >> >> /Contents {contentObjNum} 0 R >>");
        }

        // Font object
        objects.Add("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>");

        // Content stream objects
        for (int i = 0; i < pageCount; i++)
        {
            var p = pages[i];
            var streamBuilder = new StringBuilder();
            streamBuilder.Append("BT\n/F1 18 Tf\n72 720 Td\n(");
            streamBuilder.Append(EscapePdfString(p.Title));
            streamBuilder.Append(") Tj\n/F1 12 Tf\n0 -25 Td\n(");
            streamBuilder.Append(EscapePdfString(p.Subtitle));
            streamBuilder.Append(") Tj\n/F1 10 Tf\n0 -35 Td\n");

            var lines = p.Body.Split('\n');
            foreach (var line in lines)
            {
                streamBuilder.Append("(");
                streamBuilder.Append(EscapePdfString(line));
                streamBuilder.Append(") Tj\n0 -18 Td\n");
            }
            streamBuilder.Append($"0 -30 Td\n(Page {i + 1} of {pageCount} -- Shelfwise Digital Archive) Tj\nET");

            var streamData = streamBuilder.ToString();
            var streamLength = Encoding.ASCII.GetByteCount(streamData);
            objects.Add($"<< /Length {streamLength} >>\nstream\n{streamData}\nendstream");
        }

        // Build entire PDF with xref table
        sb.Append("%PDF-1.4\n");
        var offsets = new List<long>();

        for (int i = 0; i < objects.Count; i++)
        {
            offsets.Add(Encoding.ASCII.GetByteCount(sb.ToString()));
            sb.Append($"{i + 1} 0 obj\n{objects[i]}\nendobj\n");
        }

        long startXref = Encoding.ASCII.GetByteCount(sb.ToString());
        sb.Append($"xref\n0 {objects.Count + 1}\n");
        sb.Append("0000000000 65535 f \n");

        foreach (var off in offsets)
        {
            sb.Append($"{off:D10} 00000 n \n");
        }

        sb.Append($"trailer\n<< /Size {objects.Count + 1} /Root 1 0 R >>\nstartxref\n{startXref}\n%%EOF\n");

        return Encoding.ASCII.GetBytes(sb.ToString());
    }

    private static string EscapePdfString(string text)
    {
        return text
            .Replace("\\", "\\\\")
            .Replace("(", "\\(")
            .Replace(")", "\\)")
            .Replace("\r", "");
    }
}
