import { useEffect, useState } from "react";
import api from "../axiosService";
import { useNavigate, Link, useParams, Links } from "react-router-dom";
import NProgress from "nprogress";

const EPAList = () => {
 
  const [specialitiesQues, setSpecialitiesQues] = useState([]);
  const navigate = useNavigate();
  const {sid} = useParams();   

  useEffect(() => {    
    api.get("/Student/getspecialitiesq/" +sid      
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
    {specialitiesQues &&  specialitiesQues.length > 0 &&
      <div>
      <h1 className="text-2xl font-bold text-education-700 mb-5 cfontcolor">EPA: {specialitiesQues[0].SpecialitiesName}</h1>
      <div className="grid grid-cols-1 md:grid-cols-1 gap-3">      
        {specialitiesQues.map((item) => (
          <Link to={`/QRGen/${sid}/${item.EpaInfoId}`} className="cbgcolor font-normal btn btn-xs sm:btn-sm md:btn-md lg:btn-lg xl:btn-xl py-2 justify-start rounded-box">
            {"["+item.EpaId + "] " + item.EpaDescription}
          </Link>
        ))}
        </div>        
        <Link to="/stdashboard">
         <div className="mt-4">            
              <button className="btn btn-neutral text-xl">Back</button>            
          </div>     
          </Link>
        </div>
        }
      </>
    
  )
}

export default EPAList
