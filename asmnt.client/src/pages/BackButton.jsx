import { useNavigate } from 'react-router-dom';
import { FaArrowLeft } from 'react-icons/fa';

const BackIcon = () => {
  const navigate = useNavigate();

  return (
    <button
      onClick={() => navigate(-1)}
      className="p-2 rounded-full cursor-pointer focus:outline-none active:scale-95 transition-transform"
      style={{ backgroundColor: 'transparent' }}
      aria-label="Go back"
    >
      <FaArrowLeft className="text-lg sm:text-xl text-gray-700" />
    </button>
  );
};

export default BackIcon;
