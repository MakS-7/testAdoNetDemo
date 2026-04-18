using ADO.NET.DAL.Models;
using Dapper;
using Npgsql;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ADO.NET.DAL
{
    internal class Dz_3
    {
        public int BulkInsertAuthors(IEnumerable<Author> authors)
        {
            using (IDbConnection db = new NpgsqlConnection("Host=localhost:5437;Username=postgres;Password=1234;Database=bbq_db;Search path=blog_shema"))
            {
                const string sql = """
                                        INSERT INTO table_authors (name, bio)
                                        VALUES (@Name, @Bio);
                                    """;

                int affectedRows = db.Execute(sql, authors);
                return affectedRows;
            }
        }

        public IEnumerable<Post> GetPostsWithAuthors()
        {
            using (IDbConnection db = new NpgsqlConnection("Host=localhost:5437;Username=postgres;Password=1234;Database=bbq_db;Search path=blog_shema"))
            {
                const string sql = """
                                        SELECT
                                            p.id AS PostId,
                                            p.title,
                                            p.content,
                                            p.author_id,
                                            a.id AS AuthorId,
                                            a.name,
                                            a.bio
                                        FROM table_posts p
                                        INNER JOIN table_authors a ON p.author_id = a.id;
                                    """;

                var posts = db.Query<Post, Author, Post>(
                    sql,
                    (post, author) =>
                    {
                        post.Author = author;
                        return post;
                    },
                    splitOn: "AuthorId"
                );

                return posts;
            }
        }


        public IEnumerable<Post> GetPostsByAuthorIds(int[] authorIds)
        {
            if (authorIds == null || authorIds.Length == 0)
            {
                return Enumerable.Empty<Post>();
            }

            using (IDbConnection db = new NpgsqlConnection("Host=localhost:5437;Username=postgres;Password=1234;Database=bbq_db;Search path=blog_shema"))
            {
                const string sql = """
                                        SELECT
                                            id,
                                            title,
                                            content,
                                            author_id AS AuthorId
                                        FROM table_posts
                                        WHERE author_id = ANY(@Ids);
                                    """;

                var posts = db.Query<Post>(sql, new { Ids = authorIds });
                return posts;
            }
        }
    }
}
