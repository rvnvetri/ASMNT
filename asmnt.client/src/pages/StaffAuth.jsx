import { useEffect, useState,useRef } from "react";
import { useFormik } from "formik";
import * as Yup from "yup";
import api from "../axiosService";
import { useNavigate,useParams } from "react-router-dom";
import { useToast } from "../context/ToastContext";
import NProgress from "nprogress";
import axios from "axios";
const StaffAuth = ({length = 6}) => {

  const {sid} = useParams();
  const {eid} = useParams();  

  const [showOTP, setshowOTP] = useState(false);
  const [phoneNumberValue, setphoneNumberValue] = useState("");
  const [otp, setOtp] = useState(Array(length).fill(""));
  const inputs = useRef([]);
  const navigate =useNavigate();
  const toast = useToast();

   const handleChange = (value, index) => {
    if (/^[0-9]?$/.test(value)) {
      const newOtp = [...otp];
      newOtp[index] = value;
      setOtp(newOtp);

      if (value && index < length - 1) {
        inputs.current[index + 1].focus();
      }
    }
  };

  const handleKeyDown = (e, index) => {
    if (e.key === "Backspace" && !otp[index] && index > 0) {
      inputs.current[index - 1].focus();
    }
  };
  const onOTPSubmit= async (param)=>{

     var payLoad={
          VerifyPhoneNumber:phoneNumberValue,
          Otp:param,
          SpecialitiesId:sid,
          EpaInfoId:eid
        }
        //alert(JSON.stringify(payLoad));
        //setphoneNumberValue(values.phoneNumber);        
        await api.post('/Otp/verify-otp',payLoad).then(res=>{ 
          if(res.data.verified = true){
            //setshowOTP(true);
            toast.success("verified successfully");
            navigate("/AssessmentRate"+"/"+sid+"/"+eid+"/"+phoneNumberValue);
          }
          else{
             toast.error("Invalid code");
          }
        }).catch((err)=>{ console.log(err);toast.error("Invalid code"); }).finally(()=>{ NProgress.done();  });;

    await api.post('/Otp/send-otp',payLoad).then(res=>{ 
          if(res.data.status == "pending"){
            setshowOTP(true);            
          }
        }).catch((err)=>{ console.log(err) }).finally(()=>{ NProgress.done();  });

  }
  const handleSubmit = (e) => {
    e.preventDefault();
    const finalOtp = otp.join("");
    if (finalOtp.length === length) {
      onOTPSubmit(finalOtp);
    } else {
      toast.error("Please enter full 6-digit OTP");
      //alert("Please enter full 6-digit OTP");
    }
  };
   const formik = useFormik({
   
    initialValues: {
      phoneNumber: "",
    },
    validationSchema: Yup.object({
      phoneNumber: Yup.string()
        .required("Phone number is required")
        .matches(/^\d{10}$/, "Phone number must be 10 digits"),
    }),
    onSubmit: async (values, { resetForm }) => {
      try {
        NProgress.start();
        var payLoad={
          phoneNumber:values.phoneNumber
        }
        setphoneNumberValue(values.phoneNumber);        
        formikOtp.setFieldValue("phoneNumber",values.phoneNumber);
        await api.post('/Otp/send-otp',payLoad).then(res=>{ 
          if(res.data.status == "pending"){
            setshowOTP(true);            
          }
        }).catch((err)=>{ console.log(err) }).finally(()=>{ NProgress.done();  });
        //const response = await axios.post("https://localhost:7279/api/Otp/send-otp'", values);
        //alert("Success! Response: " + JSON.stringify(response.data));
        //resetForm();
      } catch (error) {
        //alert("Failed to submit phone number");
        //alert(JSON.stringify(error));
        //console.log(error);
      }
    },
  });
  

  const formikOtp = useFormik({

    initialValues: {
      phoneNumber: phoneNumberValue,
      Otp:""
    },
    validationSchema: Yup.object({
      Otp: Yup.string()
        .required("It is required")
        .matches(/^\d{6}$/, "It must be 6 digits"),
    }),
    onSubmit: async (values, { resetForm }) => {
      try {
        var payLoad={
          phoneNumber:values.phoneNumber,
          Otp:values.Otp,
        }
        //setphoneNumberValue(values.phoneNumber);        
        await api.post('/Otp/verify-otp',payLoad).then(res=>{ 
          if(res.data.verified = true){
            //setshowOTP(true);
            
          }
        });
        //const response = await axios.post("https://localhost:7279/api/Otp/send-otp'", values);
        //alert("Success! Response: " + JSON.stringify(response.data));
        //resetForm();
      } catch (error) {
        //alert("Failed to submit phone number");
        //alert(JSON.stringify(error));
        //console.log(error);
      }
    },
  });

  return (
    <div className="flex justify-center items-center min-h-screen bg-base-100">
      {showOTP === false && 
      <form onSubmit={formik.handleSubmit} className="bg-white p-8 rounded shadow-md w-full max-w-sm">
        <div className="form-control mb-4">
          <h2>Phone Number</h2>
          
          <input
            type="text"
            name="phoneNumber"
            maxLength="10"
            className={`input input-bordered w-full ${formik.touched.phoneNumber && formik.errors.phoneNumber ? 'input-error' : ''}`}
            value={formik.values.phoneNumber}
            onChange={formik.handleChange}
            onBlur={formik.handleBlur}
          />
          {formik.touched.phoneNumber && formik.errors.phoneNumber && (
            <span className="text-error text-sm mt-1">{formik.errors.phoneNumber}</span>
          )}
        </div>
        <button type="submit" className="btn btn-primary w-full">
          Send
        </button>
      </form>}
      {showOTP === true && 
      <form onSubmit={handleSubmit} className="lex flex-col items-center space-y-6">
        <div className="flex space-x-2">
        {otp.map((digit, index) => (
          <input
            key={index}
            ref={(el) => (inputs.current[index] = el)}
            type="text"
            maxLength="1"
            value={digit}
            onChange={(e) => handleChange(e.target.value, index)}
            onKeyDown={(e) => handleKeyDown(e, index)}
            className="input input-bordered w-12 h-12 text-center text-xl font-semibold"
          />
        ))}
      </div>
        
        <button type="submit" className="btn btn-primary w-full">
          Submit
        </button>
      </form>}
    </div>
  )
}

export default StaffAuth
