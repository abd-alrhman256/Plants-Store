using FinalProject.Core.Models;

namespace FinalProject.Core.Repository
{
    public interface ILight_Requirements_Repository
    {
        List<LightRequirement> GET_ALL_LIGHTS();

        LightRequirement? GET_LIGHT_BY_ID(int lightId);

        void CREATE_LIGHT(LightRequirement light);

        void UPDATE_LIGHT(LightRequirement light);

        void DELETE_LIGHT(int lightId);
    }
}
