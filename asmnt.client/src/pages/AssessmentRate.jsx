import { useEffect, useState,useRef } from "react";
import { useNavigate, Link, useParams, Links } from "react-router-dom";
import NProgress from "nprogress";
import api from "../axiosService";
import { useFormik } from "formik";
import * as Yup from "yup";
import VoiceTextarea from "./voice-textarea";
const AssessmentRate = () => {
  const {sid} = useParams();
  const {eid} = useParams();    
  const {ph} = useParams();  
  const {vt} =useRef(null);
const navigate = useNavigate();
  const [selectedId, setSelectedId] = useState(null);

  const [performanceLevels, setPerformanceLevels] = useState(null);

  const handleSelect = (id) => {
    setSelectedId(id);
  };

  useEffect( ()=>
    {
    NProgress.start();
    api.get("/Otp/get-performance-level/"+eid
    //   ,{
    //   headers: {
    //     Authorization: `Bearer ${token}`,
    //   },
    // }
  ).then(res => {      
      setPerformanceLevels(res.data);      
    })
    .catch(() => setPerformanceLevels([])).finally(()=>{ NProgress.done();  });  
  },[]);

   const formik = useFormik({
    initialValues: {
      performanceLevel: "", // stores PerformanceLevelInfoId
      comments: "",
    },
    validationSchema: Yup.object({
      performanceLevel: Yup.string().required("Please select a performance level"),
    }),
    onSubmit: async (values) => {           
      let payLoad={};
      payLoad={
        SpecialitiesId:sid,
        EpaInfoId:eid,
        PerformanceLevelInfoId:values.performanceLevel,
        RankInfoId:values.performanceLevel,
        FacultyOTP:ph,
        FacultyComments:values.comments

      };      
      try {
        // Replace with your actual API
        const response = await api.post("/Otp/eperformance", payLoad).then(res=>{
          navigate("/success");
        }).catch(err=>{  alert(err);  });
        //alert("Submitted: " + JSON.stringify(response.data));
      } catch (error) {
        console.error(error);
        alert("Error submitting performance level");
      }
    },
  });
 




  return (
    
    <form onSubmit={formik.handleSubmit} className="max-w-2xl mx-auto p-4">
      {performanceLevels && performanceLevels.length > 0 &&
      <>
      <h2 className="text-xl font-bold mb-4">{performanceLevels[0].EpaDescription}</h2>
      
      <div className="grid gap-4">
        {performanceLevels.map((level) => (
          <label
            key={level.PerformanceLevelInfoId}
            htmlFor={`radio-${level.PerformanceLevelInfoId}`}
            className={`cursor-pointer rounded-lg p-4 shadow-md flex flex-col gap-2 transition-all duration-200 ${
              formik.values.performanceLevel === String(level.PerformanceLevelInfoId)
                ? "ring-2 ring-primary"
                : "hover:ring-1 hover:ring-gray-400"
            }`}
            // style={{
            //   backgroundColor: level.BackColor,
            //   color: level.FontColor,
            // }}
          >
            <div className="flex items-center justify-between">
              <span className="font-semibold">{level.RankDesc}</span>
              <input 
                type="radio"
                name="performanceLevel"
                id={`radio-${level.PerformanceLevelInfoId}`}
                value={level.PerformanceLevelInfoId}
                checked={formik.values.performanceLevel === String(level.PerformanceLevelInfoId)}
                onChange={formik.handleChange}
                className="radio radio-primary"
              />
            </div>
            <p className="text-sm">{level.PerformenceLevelDescription}</p>
          </label>
        ))}
      </div>

      {formik.touched.performanceLevel && formik.errors.performanceLevel && (
        <p className="text-error text-sm mt-2">{formik.errors.performanceLevel}</p>
      )}
      <div className="max-w-2xl mx-auto p-2">
         
            <VoiceTextarea
              name="comments"
              value={formik.values.comments}
              onChange={formik.handleChange}
              label="Comments"
              placeholder="Type your comments or use voice input..."
            />
            {formik.touched.comments && formik.errors.comments && (
              <div className="text-red-500 text-sm mt-1">{formik.errors.comments}</div>
            )}        
      </div>

      <div className="mt-6 text-left">
        <button type="submit" className="btn btn-primary w-1/1">
          Submit
        </button>
      </div>
      </>
    }
    </form>
    
  )
}

export default AssessmentRate
