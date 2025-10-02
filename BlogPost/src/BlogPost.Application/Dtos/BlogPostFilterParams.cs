using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogPost.Application.Dtos;

public class BlogPostFilterParams
{
    public int Skip { get; set; }
    public int Take { get; set; }
}
