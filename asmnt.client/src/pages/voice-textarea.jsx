import { useState, useRef, useEffect } from "react"

const VoiceTextarea = ({
  name,
  value,
  onChange,
  placeholder = "Type or speak...",
  label = "Comments",
  className = "",
}) => {
  const [isListening, setIsListening] = useState(false)
  const recognitionRef = useRef(null)
  const baseValueRef = useRef("") // Store the original value when speech starts
  const lastResultLengthRef = useRef(0) // Track processed speech length

  const SpeechRecognition =
    typeof window !== "undefined" ? window.SpeechRecognition || window.webkitSpeechRecognition : null

  const startListening = () => {
    if (!SpeechRecognition) {
      alert("Speech Recognition not supported in this browser.")
      return
    }

    // Store the current value as base when starting speech
    baseValueRef.current = value || ""
    lastResultLengthRef.current = 0

    const recognition = new SpeechRecognition()
    recognition.lang = "en-US"
    recognition.continuous = true
    recognition.interimResults = false // Set to false to avoid interim results

    recognition.onresult = (event) => {
      // Get all final results
      let fullTranscript = ""
      for (let i = 0; i < event.results.length; i++) {
        if (event.results[i].isFinal) {
          fullTranscript += event.results[i][0].transcript + " "
        }
      }

      // Only get the new part that we haven't processed yet
      const newTranscript = fullTranscript.substring(lastResultLengthRef.current)

      if (newTranscript.trim()) {
        // Update the last processed length
        lastResultLengthRef.current = fullTranscript.length

        // Combine base value with all speech so far
        const newValue = baseValueRef.current + (baseValueRef.current ? " " : "") + fullTranscript.trim()

        // Create synthetic event
        const syntheticEvent = {
          target: {
            name,
            value: newValue,
          },
          persist: () => {},
        }

        onChange(syntheticEvent)
      }
    }

    recognition.onerror = (e) => {
      console.error("Speech Recognition Error", e)
      if (e.error === "not-allowed") {
        alert("Microphone access denied. Please allow microphone access and try again.")
      }
      setIsListening(false)
    }

    recognition.onend = () => {
      setIsListening(false)
    }

    recognition.start()
    recognitionRef.current = recognition
    setIsListening(true)
  }

  const stopListening = () => {
    if (recognitionRef.current) {
      recognitionRef.current.stop()
      recognitionRef.current = null
    }
    setIsListening(false)
    // Reset refs
    baseValueRef.current = ""
    lastResultLengthRef.current = 0
  }

  // Cleanup on unmount
  useEffect(() => {
    return () => {
      if (recognitionRef.current) {
        recognitionRef.current.stop()
      }
    }
  }, [])

  return (
    <div className={className}>
      <label className="block mb-2 text-lg font-semibold text-gray-700">{label}</label>
      <textarea
        name={name}
        className="w-full h-40 px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500 resize-none"
        placeholder={placeholder}
        value={value}
        onChange={onChange}
      />
      <div className="flex gap-4 mt-4">
        <button
          type="button"
          className={`px-4 py-2 bg-green-600 text-white rounded-md hover:bg-green-700 focus:outline-none focus:ring-2 focus:ring-green-500 focus:ring-offset-2 transition-colors duration-200 ${
            isListening ? "opacity-50 cursor-not-allowed" : ""
          }`}
          onClick={startListening}
          disabled={isListening}
        >
          🎙 {isListening ? "Listening..." : "Start Listening"}
        </button>
        <button
          type="button"
          className="px-4 py-2 bg-red-600 text-white rounded-md hover:bg-red-700 focus:outline-none focus:ring-2 focus:ring-red-500 focus:ring-offset-2 disabled:opacity-50 disabled:cursor-not-allowed transition-colors duration-200"
          onClick={stopListening}
          disabled={!isListening}
        >
          🛑 Stop Listening
        </button>
      </div>
      {isListening && (
        <div className="mt-2 text-sm text-green-600 flex items-center">
          <div className="animate-pulse mr-2">🔴</div>
          Listening continuously... Click "Stop Listening" when done.
        </div>
      )}
    </div>
  )
}

export default VoiceTextarea
