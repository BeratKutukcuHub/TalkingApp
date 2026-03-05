import { FaGoogle } from 'react-icons/fa';

const GoogleButton = () => {
  return (
    <button
      type="button"
      className="inline-flex w-full items-center justify-center gap-2 rounded-xl border border-[#BFC9D1] bg-[#EAEFEF] px-4 py-2.5 text-sm font-semibold text-[#25343F] transition hover:border-[#25343F]/45 hover:bg-[#dde5ea]"
    >
      <FaGoogle size={15} className="text-[#DB4437]" />
      Google ile devam et
    </button>
  );
};

export default GoogleButton;
