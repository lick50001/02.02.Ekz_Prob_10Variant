using System;
using System.Collections.Generic;
using System.Text;

namespace Common
{
    public class NewItem
    {
        public string Title { get; set; } = "";
        public string Desc { get; set; } = "";
        public DateTime Date { get; set; }
        public string Link { get; set; } = "";
        public string LinkImg { get; set; } = "";

        public NewItem(string title, string desc, DateTime date, string link, string linkImg)
        {
            Title = title;
            Desc = desc;
            Date = date;
            Link = link;
            LinkImg = linkImg;
        }
        public NewItem() { }
    }
}
