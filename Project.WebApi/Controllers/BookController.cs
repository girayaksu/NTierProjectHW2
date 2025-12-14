using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Project.Bll.Dtos;
using Project.Bll.Managers.Abstracts;
using Project.WebApi.Models.RequestModels.Books;
using Project.WebApi.Models.ResponseModels.Books;

namespace Project.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookManager _bookManager;
        private readonly IMapper _mapper;

        public BookController(IBookManager bookManager, IMapper mapper)
        {
            _bookManager = bookManager;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> BooksList()
        {
            List<BookDto> values = await _bookManager.GetAllAsync();
            List<BookResponseModel> responseModel = _mapper.Map<List<BookResponseModel>>(values);
            return Ok(responseModel);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBook(int id)
        {
            BookDto value = await _bookManager.GetByIdAsync(id);
            return Ok(_mapper.Map<BookResponseModel>(value));
        }

        [HttpPost]
        public async Task<IActionResult> CreateBook(CreateBookRequestModel model)
        {
            BookDto book = _mapper.Map<BookDto>(model);
            await _bookManager.CreateAsync(book);
            return Ok("Kitap ekleme başarılıdır");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateBook(UpdateBookRequestModel model)
        {
            BookDto book = _mapper.Map<BookDto>(model);
            await _bookManager.UpdateAsync(book);
            return Ok("Kitap güncelleme başarılıdır");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PacifyBook(int id)
        {
            string mesaj = await _bookManager.SoftDeleteAsync(id);
            return Ok(mesaj);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            string mesaj = await _bookManager.HardDeleteAsync(id);
            return Ok(mesaj);
        }
    }
}





