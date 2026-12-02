package com.identixia.facesdk.maui;

import android.content.Context;
import com.identixia.facesdk.FaceEngineHost;
import java.util.HashMap;
import java.util.Iterator;
import java.util.Map;
import org.json.JSONArray;
import org.json.JSONObject;

/**
 * Java entry point for .NET MAUI JNI. Arguments and results are JSON strings so the
 * C# façade stays identical to Flutter / React Native / Capacitor.
 */
public final class FaceSdkMauiBridge {
  private static FaceEngineHost host;

  private FaceSdkMauiBridge() {}

  public static synchronized void ensure(Context context) {
    if (host == null) {
      host = new FaceEngineHost(context.getApplicationContext());
    }
  }

  public static synchronized String call(Context context, String method, String argsJson)
      throws Exception {
    ensure(context);
    Map<String, Object> args = parseArgs(argsJson);
    Object result = host.handle(method, args);
    return encode(result);
  }

  public static synchronized void dispose() {
    if (host != null) {
      host.dispose();
      host = null;
    }
  }

  private static Map<String, Object> parseArgs(String argsJson) throws Exception {
    Map<String, Object> out = new HashMap<>();
    if (argsJson == null || argsJson.isBlank()) return out;
    JSONObject o = new JSONObject(argsJson);
    Iterator<String> keys = o.keys();
    while (keys.hasNext()) {
      String k = keys.next();
      out.put(k, fromJson(o.get(k)));
    }
    return out;
  }

  private static Object fromJson(Object v) throws Exception {
    if (v == null || v == JSONObject.NULL) return null;
    if (v instanceof JSONObject) {
      JSONObject o = (JSONObject) v;
      Map<String, Object> m = new HashMap<>();
      Iterator<String> keys = o.keys();
      while (keys.hasNext()) {
        String k = keys.next();
        m.put(k, fromJson(o.get(k)));
      }
      return m;
    }
    if (v instanceof JSONArray) {
      JSONArray a = (JSONArray) v;
      Object[] arr = new Object[a.length()];
      for (int i = 0; i < a.length(); i++) arr[i] = fromJson(a.get(i));
      return arr;
    }
    return v;
  }

  private static String encode(Object result) throws Exception {
    if (result == null) return "null";
    if (result instanceof String) return JSONObject.quote((String) result);
    if (result instanceof Number || result instanceof Boolean) return String.valueOf(result);
    if (result instanceof Map) {
      @SuppressWarnings("unchecked")
      Map<String, Object> map = (Map<String, Object>) result;
      return new JSONObject(map).toString();
    }
    if (result instanceof Iterable) {
      JSONArray a = new JSONArray();
      for (Object item : (Iterable<?>) result) {
        if (item instanceof Map) {
          @SuppressWarnings("unchecked")
          Map<String, Object> m = (Map<String, Object>) item;
          a.put(new JSONObject(m));
        } else {
          a.put(item);
        }
      }
      return a.toString();
    }
    return JSONObject.quote(String.valueOf(result));
  }
}
