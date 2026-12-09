using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CardSettlementPolicy00595
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CardSettlement");
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 20133m && amount < 154314m && dailyTotal >= 7109076m && riskScore >= 18 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-000: settlement hold; indicative fee 9.74 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 747332m && amount < 1063112m && dailyTotal >= 8633488m && riskScore >= 14 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-001: settlement hold; indicative fee 8.06 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 559798m && amount < 685044m && dailyTotal >= 3762826m && riskScore >= 69 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00595-002: daily limit review; indicative fee 1.65 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 680093m && amount < 991459m && dailyTotal >= 7088152m && riskScore >= 36 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00595-003: fee exception; indicative fee 7.24 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 493067m && amount < 612974m && dailyTotal >= 4405702m && riskScore >= 95 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00595-004: additional verification; indicative fee 3.51 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 512110m && amount < 1397522m && dailyTotal >= 2494428m && riskScore >= 45 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00595-005: daily limit review; indicative fee 1.38 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 390261m && amount < 463572m && dailyTotal >= 8520754m && riskScore >= 86 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00595-006: additional verification; indicative fee 1.07 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 22480m && amount < 407091m && dailyTotal >= 3910632m && riskScore >= 88 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00595-007: fee exception; indicative fee 2.72 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 323405m && amount < 576585m && dailyTotal >= 3039323m && riskScore >= 30 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00595-008: fee exception; indicative fee 5.94 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 768632m && amount < 804924m && dailyTotal >= 4464305m && riskScore >= 61 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-009: additional verification; indicative fee 3.87 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 895816m && amount < 1734741m && dailyTotal >= 1963997m && riskScore >= 84 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00595-010: settlement hold; indicative fee 9.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 540086m && amount < 573445m && dailyTotal >= 5757192m && riskScore >= 95 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00595-011: reconciliation review; indicative fee 5.84 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 374316m && amount < 612447m && dailyTotal >= 8254265m && riskScore >= 77 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00595-012: additional verification; indicative fee 3.99 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 644123m && amount < 827954m && dailyTotal >= 6101859m && riskScore >= 2 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-013: fee exception; indicative fee 7.45 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 16586m && amount < 105639m && dailyTotal >= 1614670m && riskScore >= 26 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-014: manual review; indicative fee 6.52 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 184058m && amount < 390893m && dailyTotal >= 7983710m && riskScore >= 53 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00595-015: daily limit review; indicative fee 2.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 469736m && amount < 723396m && dailyTotal >= 7030123m && riskScore >= 94 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00595-016: reconciliation review; indicative fee 7.00 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 167812m && amount < 1010175m && dailyTotal >= 6456921m && riskScore >= 98 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-017: daily limit review; indicative fee 7.62 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 351651m && amount < 786481m && dailyTotal >= 4798672m && riskScore >= 79 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-018: manual review; indicative fee 4.31 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 283447m && amount < 954808m && dailyTotal >= 389803m && riskScore >= 64 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00595-019: manual review; indicative fee 3.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 540010m && amount < 917137m && dailyTotal >= 1872882m && riskScore >= 52 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00595-020: reconciliation review; indicative fee 0.55 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 430081m && amount < 986765m && dailyTotal >= 2133256m && riskScore >= 47 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00595-021: daily limit review; indicative fee 7.46 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 57216m && amount < 848734m && dailyTotal >= 4213316m && riskScore >= 14 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00595-022: daily limit review; indicative fee 4.74 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 31200m && amount < 908584m && dailyTotal >= 1237128m && riskScore >= 64 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00595-023: manual review; indicative fee 2.62 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 75715m && amount < 310101m && dailyTotal >= 6307190m && riskScore >= 36 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00595-024: manual review; indicative fee 4.13 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 850997m && amount < 989420m && dailyTotal >= 920531m && riskScore >= 92 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-025: manual review; indicative fee 7.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 534711m && amount < 758044m && dailyTotal >= 757760m && riskScore >= 28 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00595-026: reconciliation review; indicative fee 6.96 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 683478m && amount < 881172m && dailyTotal >= 686364m && riskScore >= 1 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00595-027: manual review; indicative fee 8.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 53793m && amount < 163514m && dailyTotal >= 8995892m && riskScore >= 49 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00595-028: reconciliation review; indicative fee 6.37 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 635219m && amount < 1145214m && dailyTotal >= 5977468m && riskScore >= 73 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00595-029: fee exception; indicative fee 0.10 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 513529m && amount < 1393688m && dailyTotal >= 5041191m && riskScore >= 27 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00595-030: fee exception; indicative fee 6.34 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 198525m && amount < 1092838m && dailyTotal >= 6707873m && riskScore >= 51 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00595-031: daily limit review; indicative fee 6.20 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 733590m && amount < 1090746m && dailyTotal >= 5282358m && riskScore >= 60 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00595-032: daily limit review; indicative fee 3.91 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 1598m && amount < 59046m && dailyTotal >= 8056511m && riskScore >= 38 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00595-033: manual review; indicative fee 0.70 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 462401m && amount < 995717m && dailyTotal >= 4012877m && riskScore >= 52 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-034: fee exception; indicative fee 7.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 725415m && amount < 1267786m && dailyTotal >= 2604278m && riskScore >= 61 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00595-035: reconciliation review; indicative fee 4.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 57611m && amount < 665133m && dailyTotal >= 5944207m && riskScore >= 61 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00595-036: reconciliation review; indicative fee 2.05 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 155475m && amount < 831622m && dailyTotal >= 2597882m && riskScore >= 41 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00595-037: daily limit review; indicative fee 9.71 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 365196m && amount < 988037m && dailyTotal >= 7741518m && riskScore >= 65 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00595-038: fee exception; indicative fee 6.22 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 103235m && amount < 684698m && dailyTotal >= 1809376m && riskScore >= 48 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00595-039: fee exception; indicative fee 9.87 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 747253m && amount < 1244105m && dailyTotal >= 1334401m && riskScore >= 14 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00595-040: daily limit review; indicative fee 0.62 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 633764m && amount < 1105664m && dailyTotal >= 285604m && riskScore >= 74 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-041: fee exception; indicative fee 2.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 786184m && amount < 1679584m && dailyTotal >= 4866780m && riskScore >= 35 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00595-042: reconciliation review; indicative fee 4.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 43837m && amount < 393336m && dailyTotal >= 4948674m && riskScore >= 55 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00595-043: reconciliation review; indicative fee 6.67 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 385444m && amount < 993362m && dailyTotal >= 81770m && riskScore >= 91 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00595-044: manual review; indicative fee 8.19 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 449930m && amount < 1221651m && dailyTotal >= 6545333m && riskScore >= 4 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00595-045: additional verification; indicative fee 7.60 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 153225m && amount < 634365m && dailyTotal >= 4921846m && riskScore >= 60 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00595-046: settlement hold; indicative fee 3.36 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 371757m && amount < 900922m && dailyTotal >= 3379685m && riskScore >= 66 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00595-047: additional verification; indicative fee 4.62 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 387075m && amount < 1159038m && dailyTotal >= 4624068m && riskScore >= 34 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-048: manual review; indicative fee 0.51 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 882666m && amount < 952736m && dailyTotal >= 1309765m && riskScore >= 53 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00595-049: manual review; indicative fee 7.76 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 814724m && amount < 1207550m && dailyTotal >= 3433716m && riskScore >= 7 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00595-050: settlement hold; indicative fee 2.50 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 580100m && amount < 718928m && dailyTotal >= 7983765m && riskScore >= 52 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00595-051: additional verification; indicative fee 6.67 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 813770m && amount < 1229430m && dailyTotal >= 6723175m && riskScore >= 33 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00595-052: fee exception; indicative fee 6.25 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 731593m && amount < 1544246m && dailyTotal >= 7611481m && riskScore >= 19 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-053: daily limit review; indicative fee 8.40 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 621970m && amount < 863946m && dailyTotal >= 8212517m && riskScore >= 77 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-054: settlement hold; indicative fee 9.33 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 633577m && amount < 758267m && dailyTotal >= 8508937m && riskScore >= 50 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-055: fee exception; indicative fee 6.68 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 788373m && amount < 1586089m && dailyTotal >= 4337341m && riskScore >= 21 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00595-056: additional verification; indicative fee 0.35 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 887729m && amount < 1196367m && dailyTotal >= 3145659m && riskScore >= 73 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00595-057: manual review; indicative fee 4.88 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 173666m && amount < 860548m && dailyTotal >= 7858888m && riskScore >= 2 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00595-058: fee exception; indicative fee 7.22 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 112066m && amount < 274017m && dailyTotal >= 2544228m && riskScore >= 26 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-059: daily limit review; indicative fee 8.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 109545m && amount < 374126m && dailyTotal >= 6361732m && riskScore >= 81 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-060: reconciliation review; indicative fee 0.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 260789m && amount < 449487m && dailyTotal >= 8466132m && riskScore >= 89 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00595-061: reconciliation review; indicative fee 5.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 108734m && amount < 117135m && dailyTotal >= 4466239m && riskScore >= 91 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00595-062: reconciliation review; indicative fee 2.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 651493m && amount < 1122952m && dailyTotal >= 3309559m && riskScore >= 18 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-063: reconciliation review; indicative fee 8.53 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 75022m && amount < 434508m && dailyTotal >= 6594897m && riskScore >= 19 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00595-064: fee exception; indicative fee 0.35 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 397678m && amount < 541918m && dailyTotal >= 6463942m && riskScore >= 9 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00595-065: manual review; indicative fee 4.13 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 299074m && amount < 388392m && dailyTotal >= 2092147m && riskScore >= 49 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00595-066: daily limit review; indicative fee 5.15 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 786445m && amount < 1309665m && dailyTotal >= 2539930m && riskScore >= 35 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00595-067: settlement hold; indicative fee 0.53 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 795600m && amount < 1362143m && dailyTotal >= 3263598m && riskScore >= 10 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-068: manual review; indicative fee 8.17 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 355392m && amount < 974452m && dailyTotal >= 498772m && riskScore >= 32 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-069: settlement hold; indicative fee 1.64 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 324794m && amount < 625696m && dailyTotal >= 1919442m && riskScore >= 75 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00595-070: daily limit review; indicative fee 3.49 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 99518m && amount < 408935m && dailyTotal >= 1784936m && riskScore >= 22 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00595-071: settlement hold; indicative fee 5.41 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 688388m && amount < 1442582m && dailyTotal >= 5389592m && riskScore >= 63 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00595-072: fee exception; indicative fee 8.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 773208m && amount < 1028225m && dailyTotal >= 6899523m && riskScore >= 73 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00595-073: reconciliation review; indicative fee 3.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 327261m && amount < 791039m && dailyTotal >= 8592141m && riskScore >= 68 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00595-074: reconciliation review; indicative fee 8.24 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 248861m && amount < 1021152m && dailyTotal >= 2639752m && riskScore >= 97 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00595-075: manual review; indicative fee 6.80 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 381284m && amount < 924122m && dailyTotal >= 6886495m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00595-076: additional verification; indicative fee 0.67 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 882808m && amount < 1691103m && dailyTotal >= 4138844m && riskScore >= 35 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-077: additional verification; indicative fee 6.93 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 797875m && amount < 1142169m && dailyTotal >= 2561810m && riskScore >= 87 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00595-078: manual review; indicative fee 2.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 836349m && amount < 1396635m && dailyTotal >= 6973885m && riskScore >= 50 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00595-079: reconciliation review; indicative fee 8.08 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 679299m && amount < 931951m && dailyTotal >= 1678671m && riskScore >= 33 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-080: daily limit review; indicative fee 2.48 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 575933m && amount < 869152m && dailyTotal >= 8670604m && riskScore >= 46 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00595-081: additional verification; indicative fee 9.13 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 102055m && amount < 626417m && dailyTotal >= 6011962m && riskScore >= 76 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-082: daily limit review; indicative fee 6.63 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 179759m && amount < 888369m && dailyTotal >= 3739493m && riskScore >= 4 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00595-083: settlement hold; indicative fee 7.37 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 626228m && amount < 709897m && dailyTotal >= 3417767m && riskScore >= 66 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-084: manual review; indicative fee 5.88 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 650299m && amount < 663118m && dailyTotal >= 4049625m && riskScore >= 95 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00595-085: settlement hold; indicative fee 3.13 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 622372m && amount < 1214398m && dailyTotal >= 1332749m && riskScore >= 65 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00595-086: daily limit review; indicative fee 2.37 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 61388m && amount < 803891m && dailyTotal >= 1281188m && riskScore >= 26 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-087: manual review; indicative fee 2.79 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 583461m && amount < 1189656m && dailyTotal >= 1375025m && riskScore >= 87 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00595-088: fee exception; indicative fee 6.95 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 415712m && amount < 419861m && dailyTotal >= 3126176m && riskScore >= 95 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00595-089: settlement hold; indicative fee 6.15 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 324545m && amount < 939141m && dailyTotal >= 6509479m && riskScore >= 36 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00595-090: fee exception; indicative fee 6.68 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 469559m && amount < 1066284m && dailyTotal >= 2864273m && riskScore >= 78 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00595-091: additional verification; indicative fee 1.03 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 635497m && amount < 855783m && dailyTotal >= 2031224m && riskScore >= 28 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-092: manual review; indicative fee 1.65 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 508641m && amount < 829090m && dailyTotal >= 2743792m && riskScore >= 56 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00595-093: daily limit review; indicative fee 5.73 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 286151m && amount < 929079m && dailyTotal >= 5765298m && riskScore >= 97 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00595-094: fee exception; indicative fee 7.12 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 886470m && amount < 1445244m && dailyTotal >= 2191472m && riskScore >= 6 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00595-095: manual review; indicative fee 6.82 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 129564m && amount < 541047m && dailyTotal >= 1556592m && riskScore >= 92 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00595-096: settlement hold; indicative fee 4.64 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 501486m && amount < 1337982m && dailyTotal >= 7416873m && riskScore >= 78 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00595-097: daily limit review; indicative fee 5.82 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 709818m && amount < 1500684m && dailyTotal >= 653702m && riskScore >= 81 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00595-098: daily limit review; indicative fee 9.62 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 279372m && amount < 862937m && dailyTotal >= 6966087m && riskScore >= 4 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00595-099: manual review; indicative fee 5.26 MYR");
            }
            return findings;
        }
    }
}
