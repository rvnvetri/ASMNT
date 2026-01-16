import { useEffect, useState } from "react";
import api from "../axiosService";
import { useNavigate, Link, useParams, Links } from "react-router-dom";
import NProgress from "nprogress";

const epa = () => {
  
  const [specialitiesQues, setSpecialitiesQues] = useState([]);
  const navigate = useNavigate();
  const {sid} = useParams();  
 

  useEffect(() => {    
    api.get("/Student/getspecialitiesq"      
    ).then(res => {
      setSpecialitiesQues(res.data);
    })
      .catch((err) => {
        setSpecialitiesQues([]);
        if (err.response?.status === 403) {
          navigate("/unauthorized");
        } else {
          console.error("API error:", err);
        }
      });
  }, []);
  
  return (
    <>
    <div>
      dsgdf
    </div>
    {specialitiesQues && 
    <>
      <h1 className="text-2xl font-bold text-education-700 mb-5 cfontcolor">EPA</h1>
      <div className="grid grid-cols-3 md:grid-cols-3 gap-3">      
        {specialitiesQues.map((item) => (
          <Link to={`/QRGen/${sid}/${0}`} className="cbgcolor btn sm:btn-sm md:btn-md lg:btn-lg xl:btn-xl py-10 justify-start rounded-box">
            <button>{item.EpaDescription}</button>
          </Link>
        ))}
        </div>        
        <Link to="/stdashboard">
         <div className="mt-4">            
              <button className="btn btn-neutral text-xl">Back</button>            
          </div>     
          </Link>
        </>
        }
      </>
  )
}

export default epa
