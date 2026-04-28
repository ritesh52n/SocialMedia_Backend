using Microsoft.EntityFrameworkCore;
using SocialMedia.Repository.DataContext;
using SocialMedia.Repository.Entity;
using SocialMedia.Repository.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialMedia.Repository.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly DatabaseContext _context;
        public UserRepository(DatabaseContext context)
        {
            _context = context;
        }
     

            public async Task<User?> GetByEmailAsync(string email)
            {
                return await _context.Users
                    .FirstOrDefaultAsync(x => x.Email == email);
            }

            public async Task<User?> GetByIdAsync(int id)
            {
                return await _context.Users
                    .FirstOrDefaultAsync(x => x.Id == id);
            }

            public async Task<bool> IsEmailExistsAsync(string email)
            {
                return await _context.Users
                    .AnyAsync(x => x.Email == email);
            }

            public async Task AddAsync(User user)
            {
                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();
            }

            public async Task UpdateAsync(User user)
            {
                _context.Users.Update(user);
                await _context.SaveChangesAsync();
            }
        }

    
}
