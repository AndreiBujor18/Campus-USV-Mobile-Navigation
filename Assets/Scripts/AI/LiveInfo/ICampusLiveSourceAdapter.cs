using System.Threading.Tasks;

public interface ICampusLiveSourceAdapter
{
    Task<CampusLiveInfoResult> FetchAsync(CampusLiveInfoRequest request);
}