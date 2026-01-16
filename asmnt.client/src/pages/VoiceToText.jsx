import React, { useState, useRef } from "react";

const VoiceTextarea = ({ name, value, onChange, onBlur }) => {

 const [text, setText] = useState("");

  const [isListening, setIsListening] = useState(false);
  const recognitionRef = useRef(null);

  const SpeechRecognition =
    window.SpeechRecognition || window.webkitSpeechRecognition;

  const startListening = () => {
    if (!SpeechRecognition) {
      alert("Speech Recognition not supported in this browser.");
      return;
    }

    const recognition = new SpeechRecognition();
    recognition.lang = "en-US";
    recognition.continuous = true;
    recognition.interimResults = false;

    recognition.onresult = (event) => {
      let spokenText = "";
      for (let i = event.resultIndex; i < event.results.length; i++) {
        spokenText += event.results[i][0].transcript + " ";
      }

      // Append to current value
      setText((prev) => prev + spokenText);
      const updatedValue = (value || "") + spokenText;
      const syntheticEvent = {
        target: {
          name,
          value: updatedValue
        }
      };
      //setText((prev) => prev + spokenText);
      //setText(e.target.value)
      onChange(syntheticEvent);
    };

    recognition.onerror = (e) => {
      console.error("Speech Recognition Error", e);
    };

    recognition.onend = () => {
      setIsListening(false);
    };

    recognition.start();
    recognitionRef.current = recognition;
    setIsListening(true);
  };

  const stopListening = () => {
    recognitionRef.current?.stop();
    setIsListening(false);
  };

  return (
    <>
      <label className="block mb-2 text-lg font-semibold text-gray-700">
        Comments
      </label>
      <textarea
        className="textarea textarea-bordered w-full h-40"
        name={name}
        placeholder="Type or speak..."
        value={value}
        onChange={onChange}
        onBlur={onBlur}
      ></textarea>

      <div className="flex gap-4 mt-4">
        <button
          type="button"
          className={`btn btn-success ${isListening ? "btn-disabled" : ""}`}
          onClick={startListening}
          disabled={isListening}
        >
          🎙 Start Listening
        </button>
        <button
          type="button"
          className="btn btn-error"
          onClick={stopListening}
          disabled={!isListening}
        >
          🛑 Stop Listening
        </button>
      </div>
    </>
  );
};

export default VoiceTextarea;
