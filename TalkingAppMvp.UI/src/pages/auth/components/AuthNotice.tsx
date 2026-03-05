type AuthNoticeProps = {
  type: 'error' | 'success';
  message: string;
};

const AuthNotice = ({ type, message }: AuthNoticeProps) => {
  const className =
    type === 'error'
      ? 'border-[#FF9B51]/60 bg-[#FF9B51]/10'
      : 'border-[#BFC9D1] bg-[#BFC9D1]/35';

  return (
    <div className={`rounded-xl border px-3 py-2 text-xs font-semibold text-[#25343F] ${className}`}>
      {message}
    </div>
  );
};

export default AuthNotice;
