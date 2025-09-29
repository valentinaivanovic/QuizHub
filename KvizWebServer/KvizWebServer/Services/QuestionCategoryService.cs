using AutoMapper;
using KvizWebServer.DTO.QuestionCategory.Request;
using KvizWebServer.DTO.QuestionCategory.Response;
using KvizWebServer.Exceptions;
using KvizWebServer.Infrastructure;
using KvizWebServer.Models.Quizzes;
using KvizWebServer.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace KvizWebServer.Services
{
    public class QuestionCategoryService : IQuestionCategoryService
    {
        private readonly IMapper _mapper;
        private readonly QuizHubDbContext _dbContext;

        public QuestionCategoryService(IMapper mapper, QuizHubDbContext dbContext)
        {
            _mapper = mapper;
            _dbContext = dbContext;
        }

        public QuestionCategoryDTO CreateQuestionCategory(CreateQuestionCategoryDTO createDto)
        {
            if (_dbContext.QuestionCategories.Any(q => q.Name == createDto.Name))
            {
                throw new AlreadyExistsException("Name", createDto.Name);
            }

            QuestionCategory questionCategory = _mapper.Map<QuestionCategory>(createDto);

            _dbContext.QuestionCategories.Add(questionCategory);

            int result = _dbContext.SaveChanges();

            if (result > 0)
            {
                QuestionCategoryDTO response = _mapper.Map<QuestionCategoryDTO>(questionCategory);

                return response;
            }
            else
            {
                throw new DataNotSavedException("QuestionCategory", createDto.Name);
            }
        }

        public void DeleteQuestionCategory(int id)
        {
            QuestionCategory category = _dbContext.QuestionCategories.Include(x => x.QuestionInformations)
                                                                     .FirstOrDefault(x => x.CategoryID == id);

            if (category.QuestionInformations != null && category.QuestionInformations.Any())
            {
                throw new EntityIsReferencedException("QuestionCategory", id.ToString());
            }

            if (category == null)
            {
                throw new NotFoundException("QuestionCategory", id);
            }

            _dbContext.QuestionCategories.Remove(category);

            int result = _dbContext.SaveChanges();

            if (result > 0)
            {
                return;
            }
            else
            {
                throw new DataNotDeletedException("QuestionCategory", id.ToString());
            }
        }

        public List<QuestionCategoryDTO> GetAllQuestionCategories()
        {
            List<QuestionCategory> categories = _dbContext.QuestionCategories.Include(x => x.QuestionInformations).ToList();

            List<QuestionCategoryDTO> questionrCategoriesDto = _mapper.Map<List<QuestionCategoryDTO>>(categories);

            foreach (QuestionCategoryDTO dto in questionrCategoriesDto)
            {
                var categoryEntity = categories.First(c => c.CategoryID == dto.CategoryID);

                if (categoryEntity.QuestionInformations != null && categoryEntity.QuestionInformations.Count > 0)
                {
                    dto.Modifiable = false;
                }
                else
                {
                    dto.Modifiable = true;
                }
            }

            return questionrCategoriesDto;
        }

        public QuestionCategoryDTO GetQuestionCategory(int id)
        {
            QuestionCategory category = _dbContext.QuestionCategories.Include(x => x.QuestionInformations).FirstOrDefault(x => x.CategoryID == id);

            if (category == null)
                throw new NotFoundException("QuestionCategory", id);

            QuestionCategoryDTO response = _mapper.Map<QuestionCategoryDTO>(category);

            if (category.QuestionInformations != null && category.QuestionInformations.Any())
            {
                response.Modifiable = false;
            }
            else
            {
                response.Modifiable = true;
            }

            return _mapper.Map<QuestionCategoryDTO>(category);
        }

        public QuestionCategoryDTO UpdateQuestionCategory(int id, UpdateQuestionCategoryDTO updateDto)
        {
            QuestionCategory category = _dbContext.QuestionCategories.Include(x => x.QuestionInformations)
                                                                     .FirstOrDefault(x => x.CategoryID == id);

            if (category.QuestionInformations != null && category.QuestionInformations.Any())
            {
                throw new EntityIsReferencedException("QuestionCategory", id.ToString());
            }

            if (category == null)
            {
                throw new NotFoundException("QuestionCategory", id);
            }

            bool duplicateNameExists = _dbContext.QuestionCategories.Any(x => x.Name == updateDto.Name && x.CategoryID != id);

            if (duplicateNameExists)
            {
                throw new AlreadyExistsException("Name", updateDto.Name);
            }

            _mapper.Map(updateDto, category);

            int result = _dbContext.SaveChanges();

            if (result > 0)
            {
                return _mapper.Map<QuestionCategoryDTO>(category);
            }
            else
            {
                throw new DataNotSavedException("QuestionCategory", id.ToString());
            }
        }
    }
}
