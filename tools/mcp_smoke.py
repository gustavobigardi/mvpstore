"""Smoke test do MCP server da MVPStore: initialize -> tools/list -> tools/call."""
import json
import subprocess
import sys
import threading

CMD = sys.argv[1:]
proc = subprocess.Popen(
    CMD, stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.PIPE,
    text=True, bufsize=1,
)

errs = []
threading.Thread(target=lambda: errs.extend(proc.stderr), daemon=True).start()


def send(obj):
    proc.stdin.write(json.dumps(obj) + "\n")
    proc.stdin.flush()


def read():
    while True:
        line = proc.stdout.readline()
        if not line:
            raise SystemExit("servidor fechou stdout\n" + "".join(errs[-20:]))
        line = line.strip()
        if not line:
            continue
        try:
            return json.loads(line)
        except json.JSONDecodeError:
            print(f"  [lixo no stdout] {line[:120]}")


send({"jsonrpc": "2.0", "id": 1, "method": "initialize", "params": {
    "protocolVersion": "2024-11-05",
    "capabilities": {},
    "clientInfo": {"name": "smoke", "version": "1.0"}}})
init = read()
print("initialize   ->", init.get("result", {}).get("serverInfo"))

send({"jsonrpc": "2.0", "method": "notifications/initialized"})

send({"jsonrpc": "2.0", "id": 2, "method": "tools/list"})
tools = read()["result"]["tools"]
print("tools/list   ->", [t["name"] for t in tools])

cases = [
    ("CASO A (com perecivel)", {"subtotal": 850, "tier": "Ouro", "primeiraCompraDoMes": True,
                                "quantidadeDeItens": 3, "contemPerecivel": True}, "4"),
    ("CASO B (sem perecivel)", {"subtotal": 850, "tier": "Ouro", "primeiraCompraDoMes": True,
                                "quantidadeDeItens": 3, "contemPerecivel": False}, "12"),
    ("CASO C (arredondamento)", {"subtotal": 520, "tier": "Bronze", "primeiraCompraDoMes": False,
                                 "quantidadeDeItens": 3, "contemPerecivel": False}, "5.5"),
]

ok = True
for i, (nome, args, esperado) in enumerate(cases, start=3):
    send({"jsonrpc": "2.0", "id": i, "method": "tools/call",
          "params": {"name": "calcular_desconto", "arguments": args}})
    r = read()
    got = r["result"]["content"][0]["text"]
    marca = "OK " if got == esperado else "FALHOU"
    ok &= got == esperado
    print(f"{marca} {nome:26} -> {got}%  (esperado {esperado}%)")

send({"jsonrpc": "2.0", "id": 99, "method": "tools/call",
      "params": {"name": "consultar_pedido", "arguments": {"id": 3}}})
r = read()
print("consultar_pedido(3) ->", r["result"]["content"][0]["text"])

proc.terminate()
print("\nRESULTADO:", "TUDO VERDE" if ok else "FALHOU")
sys.exit(0 if ok else 1)
