import socket

request = bytes.fromhex("00 01 00 00 00 06 10 02 00 FF 00 01")

with socket.create_connection(("127.0.0.1", 502), timeout=3) as s:
    s.sendall(request)
    response = s.recv(1024)

# В 8-м байте лежит длина строки, с 9-го байта начинаются сами данные
data_len = response
data_bytes = response[9 : ]
text = data_bytes.decode("utf-8")

print(text)