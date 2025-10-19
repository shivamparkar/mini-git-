using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Git.Models;

namespace Git.Repository
{
    public class Repository
    {
        private string repoPath = ".git";
        private string commitsPath;
        private string indexPath;
        private string headPath;
        private Dictionary<string, string> staging = new Dictionary<string, string>();

        public Repository()
        {
            commitsPath = Path.Combine(repoPath, "commits");
            indexPath = Path.Combine(repoPath, "index.json");
            headPath = Path.Combine(repoPath, "HEAD.txt");
        }

        public void Init()
        {
            if (!Directory.Exists(repoPath))
            {
                Directory.CreateDirectory(repoPath);
                Directory.CreateDirectory(commitsPath);
                Utils.SaveJson(indexPath, staging);
                File.WriteAllText(headPath, string.Empty);
                Console.WriteLine("Repository initialized.");
            }
            else
            {
                Console.WriteLine("Repository already exists.");
            }
        }

        public void Add(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("File does not exist.");
                return;
            }

            string hash = Utils.GetFileHash(filePath);
            staging[filePath] = hash;
            Utils.SaveJson(indexPath, staging);
            Console.WriteLine($"Added {filePath} to staging.");
        }


        public void Commit(string message)
        {
            if (staging.Count == 0)
            {
                Console.WriteLine("Nothing to commit.");
                return;
            }

            string commitId = Utils.GenerateCommitId();
            Commit newCommit = new Commit(commitId, message, staging);
            string commitFile = Path.Combine(commitsPath, commitId + ".json");
            Utils.SaveJson(commitFile, newCommit);

            File.WriteAllText(headPath, commitId);

            // Clear staging
            staging.Clear();
            Utils.SaveJson(indexPath, staging);

            Console.WriteLine($"Committed as {commitId}: {message}");
        }
    }
}
