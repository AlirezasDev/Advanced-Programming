using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace A9_cs
{
    public class MovieAnalysis
    {
        public MovieData[] MovieDatas;

        public MovieAnalysis(string path)
        {
            string[] lines = File.ReadAllLines(path);
            List<MovieData> movies = new List<MovieData>();
            for (int i = 1; i < lines.Length - 1; i++)
            {
                try
                {
                    var t = new MovieData(lines[i].Replace(" ", "").Split(','));
                    movies.Add(t);
                }
                catch
                {
                }
            }
            MovieDatas = movies.ToArray();
        }

        public long AllDataCount() => MovieDatas.LongLength;

        public long AllMoviesIn2014() => MovieDatas.LongCount(m => m.year == 2014);

        public string[] AllAmbiguous() =>
            MovieDatas
                .Where(m => m.color == MovieColor.Ambigous)
                .Select(m => m.movie_title)
                .ToArray();

        public string MostDirector() =>
            MovieDatas
                .GroupBy(m => m.directorName)
                .OrderByDescending(g => g.Count())
                .First().Key;

        public string[] FiveBestMovies() =>
            MovieDatas
                .OrderByDescending(m => m.imdb_score)
                .Take(5)
                .Select(m => $"{m.movie_title} {m.year}")
                .ToArray();

        public string DirectorWithMaximomDuration()
        {
            var top = MovieDatas
                .GroupBy(m => m.directorName)
                .Select(g => new { Name = g.Key, Total = g.Sum(m => m.duration ?? 0) })
                .OrderByDescending(x => x.Total)
                .First();
            return $"{top.Name} {top.Total}";
        }

        public Tuple<string, string> MinMaxCriticMovie()
        {
            var ordered = MovieDatas.OrderByDescending(m => m.num_critic).ToArray();
            return Tuple.Create(ordered.First().movie_title, ordered.Last().movie_title);
        }

        public long? YearWithMostMovies() =>
            MovieDatas
                .GroupBy(m => m.year)
                .OrderByDescending(g => g.Count())
                .First().Key;

        public string MostEfficientMovie() =>
            MovieDatas
                .Where(m => m.budget > 0)
                .OrderByDescending(m => (double)(m.imdb_score ?? 0) / m.budget.Value)
                .First().movie_title;

        public string[] MoviesAppropriate(ContentRating cr) =>
            MovieDatas
                .Where(m => m.content_rating == cr && m.language == "English")
                .OrderByDescending(m => m.year)
                .Take(3)
                .Select(m => m.movie_title)
                .ToArray();

        public string[] BestDirectorName() =>
            MovieDatas
                .Where(m => m.country == "Iran")
                .GroupBy(m => m.directorName)
                .OrderByDescending(g => g.Average(m => m.imdb_score))
                .Take(2)
                .Select(g => g.Key)
                .ToArray();

        public string MostActorMovie() =>
            MovieDatas
                .SelectMany(m => new[] { m.actor_1_name, m.actor_2_name, m.actor_3_name })
                .Where(a => !string.IsNullOrEmpty(a))
                .GroupBy(a => a)
                .OrderByDescending(g => g.Count())
                .First().Key;

        public string ActionMovies() =>
            string.Join(" ",
                MovieDatas
                    .Where(m => m.genres.Contains("Action"))
                    .OrderByDescending(m => m.imdb_score)
                    .Take(3)
                    .Select(m => m.movie_title));

        public double? DramaMoviesOfJohnnyDepp() =>
            MovieDatas
                .Where(m => m.actor_1_name == "JohnnyDepp" && m.genres.Contains("Drama"))
                .Average(m => m.budget);
    }
}
