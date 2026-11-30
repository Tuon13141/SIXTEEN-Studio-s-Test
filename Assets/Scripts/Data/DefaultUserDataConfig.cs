using System;
using UnityEngine;

namespace SixteenStudio.SDKIntegration.Data
{
    [CreateAssetMenu(fileName = "DefaultUserData", menuName = "Sixteen Studio/Default User Data")]
    public sealed class DefaultUserDataConfig : ScriptableObject
    {
        private const string ResourcePath = "DefaultUserData";
        private static DefaultUserDataConfig _cached;

        [SerializeField] private UserData _defaultData = new UserData();

        public static UserData CreateUserData()
        {
            if (_cached == null)
            {
                _cached = Resources.Load<DefaultUserDataConfig>(ResourcePath);
            }

            if (_cached == null || _cached._defaultData == null)
            {
                return new UserData();
            }

            string json = JsonUtility.ToJson(_cached._defaultData);
            UserData data = JsonUtility.FromJson<UserData>(json);
            if (data == null)
            {
                data = new UserData();
            }

            data.schemaVersion = UserDataService.CurrentSchemaVersion;
            return data;
        }
    }
}
