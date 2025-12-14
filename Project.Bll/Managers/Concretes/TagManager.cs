using AutoMapper;
using Project.Bll.Dtos;
using Project.Bll.Managers.Abstracts;
using Project.Dal.Repositories.Abstracts;
using Project.Entities.Models;

namespace Project.Bll.Managers.Concretes
{
    public class TagManager : BaseManager<TagDto, Tag>, ITagManager
    {
        public TagManager(ITagRepository repository, IMapper mapper) : base(repository, mapper) { }
    }
}





