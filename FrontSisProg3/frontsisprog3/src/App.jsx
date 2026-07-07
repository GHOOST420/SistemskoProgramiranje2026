import { useState } from "react";
import "./App.css";


function App() {

    const [language, setLanguage] = useState("CSharp");
    const [data, setData] = useState(null);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState("");



    async function getRepositories() {

        setLoading(true);
        setError("");

        try {

            const response =
                await fetch(
                    `http://localhost:5000/Github?language=${language}`
                );


            if (!response.ok) {
                throw new Error("Request failed");
            }


            const result =
                await response.json();


            setData(result);

        }
        catch (err) {

            setError(err.message);

        }
        finally {

            setLoading(false);

        }
    }



    return (
        <div className="container">

            <h1>
                GitHub Repository Monitor
            </h1>


            <div className="search">

                <input
                    value={language}
                    onChange={
                        e => setLanguage(e.target.value)
                    }
                    placeholder="Programming language"
                />


                <button onClick={getRepositories}>
                    Search
                </button>

            </div>



            {
                loading &&
                <h3>
                    Loading...
                </h3>
            }



            {
                error &&
                <p className="error">
                    {error}
                </p>
            }




            {
                data &&
                <>

                    <h2>
                        Repositories
                    </h2>


                    <table>

                        <thead>
                            <tr>
                                <th>Name</th>
                                <th>Author</th>
                                <th>Stars</th>
                                <th>Forks</th>
                                <th>Commits</th>
                            </tr>
                        </thead>


                        <tbody>

                            {
                                data.repositories.map(repo => (

                                    <tr key={repo.fullName}>

                                        <td>
                                            <a
                                                href={repo.url}
                                                target="_blank"
                                            >
                                                {repo.name}
                                            </a>
                                        </td>


                                        <td>
                                            {repo.owner}
                                        </td>


                                        <td>
                                            {repo.stars}
                                        </td>


                                        <td>
                                            {repo.forks}
                                        </td>


                                        <td>
                                            {repo.commitCount ?? 0}
                                        </td>


                                    </tr>

                                ))
                            }

                        </tbody>

                    </table>



                    <h2>
                        Commits by authors
                    </h2>


                    <ul>

                        {
                            Object.entries(data.authors)
                                .map(([author, count]) => (

                                    <li key={author}>
                                        <b>{author}</b> : {count} commits
                                    </li>

                                ))
                        }

                    </ul>


                </>
            }


        </div>
    );
}


export default App;