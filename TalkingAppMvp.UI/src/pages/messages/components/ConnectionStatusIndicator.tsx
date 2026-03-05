type ConnectionStatusIndicatorProps = {
  isConnected: boolean;
  isConnecting: boolean;
  connectionError: string | null;
};

const ConnectionStatusIndicator = ({ isConnected, isConnecting, connectionError }: ConnectionStatusIndicatorProps) => {
  return (
    <div className="mb-2 flex items-center justify-end px-2">
      <div className="flex items-center space-x-2">
        <div
          className={`h-2 w-2 rounded-full ${
            isConnected
              ? 'bg-green-500'
              : isConnecting
              ? 'bg-yellow-500 animate-pulse'
              : 'bg-red-500'
          }`}
        />
        <span className="text-xs text-[#25343F]/60">
          {isConnected
            ? 'Çevrimiçi'
            : isConnecting
            ? 'Bağlanıyor...'
            : connectionError
            ? 'Bağlantı Hatası'
            : 'Çevrimdışı'}
        </span>
      </div>
    </div>
  );
};

export default ConnectionStatusIndicator;
