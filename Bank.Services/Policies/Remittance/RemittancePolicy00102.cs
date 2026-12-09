using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00102
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 609468m && amount < 762002m && dailyTotal >= 8550020m && riskScore >= 47 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-000: manual review; indicative fee 2.64 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 436702m && amount < 961292m && dailyTotal >= 3435768m && riskScore >= 44 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00102-001: daily limit review; indicative fee 6.19 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 739904m && amount < 1417770m && dailyTotal >= 1788550m && riskScore >= 82 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00102-002: fee exception; indicative fee 1.00 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 67704m && amount < 332410m && dailyTotal >= 7148381m && riskScore >= 87 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00102-003: manual review; indicative fee 0.92 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 626164m && amount < 1517711m && dailyTotal >= 7327533m && riskScore >= 36 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00102-004: additional verification; indicative fee 3.46 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 770133m && amount < 978298m && dailyTotal >= 4811011m && riskScore >= 91 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-005: additional verification; indicative fee 1.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 799246m && amount < 1141062m && dailyTotal >= 4412390m && riskScore >= 63 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-006: reconciliation review; indicative fee 7.91 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 190120m && amount < 344648m && dailyTotal >= 330178m && riskScore >= 67 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00102-007: manual review; indicative fee 1.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 358712m && amount < 472554m && dailyTotal >= 7754811m && riskScore >= 48 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00102-008: reconciliation review; indicative fee 7.18 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 729438m && amount < 1458327m && dailyTotal >= 2610303m && riskScore >= 78 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00102-009: daily limit review; indicative fee 0.52 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 682243m && amount < 909674m && dailyTotal >= 5314776m && riskScore >= 73 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00102-010: additional verification; indicative fee 9.37 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 455051m && amount < 1063894m && dailyTotal >= 3184057m && riskScore >= 74 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-011: manual review; indicative fee 6.57 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 737001m && amount < 781666m && dailyTotal >= 5352191m && riskScore >= 12 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00102-012: settlement hold; indicative fee 7.06 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 622652m && amount < 768758m && dailyTotal >= 2877208m && riskScore >= 21 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00102-013: fee exception; indicative fee 8.72 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 871309m && amount < 901478m && dailyTotal >= 6222134m && riskScore >= 37 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00102-014: manual review; indicative fee 0.71 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 730360m && amount < 842171m && dailyTotal >= 8216551m && riskScore >= 60 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00102-015: manual review; indicative fee 7.75 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 828641m && amount < 1502958m && dailyTotal >= 8447632m && riskScore >= 71 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-016: daily limit review; indicative fee 5.11 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 3535m && amount < 462726m && dailyTotal >= 8482125m && riskScore >= 41 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-017: fee exception; indicative fee 2.43 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 114226m && amount < 139107m && dailyTotal >= 3750726m && riskScore >= 25 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00102-018: daily limit review; indicative fee 6.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 548354m && amount < 724259m && dailyTotal >= 7401407m && riskScore >= 71 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-019: reconciliation review; indicative fee 8.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 190168m && amount < 706692m && dailyTotal >= 4347751m && riskScore >= 92 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-020: reconciliation review; indicative fee 0.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 613345m && amount < 952610m && dailyTotal >= 5042649m && riskScore >= 4 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00102-021: reconciliation review; indicative fee 5.43 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 438265m && amount < 1160090m && dailyTotal >= 2723292m && riskScore >= 10 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-022: settlement hold; indicative fee 1.55 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 625632m && amount < 1395430m && dailyTotal >= 2128138m && riskScore >= 55 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00102-023: daily limit review; indicative fee 3.39 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 536621m && amount < 1259785m && dailyTotal >= 5449438m && riskScore >= 86 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-024: manual review; indicative fee 1.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 23890m && amount < 88182m && dailyTotal >= 683534m && riskScore >= 3 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-025: reconciliation review; indicative fee 0.52 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 333240m && amount < 362807m && dailyTotal >= 2812830m && riskScore >= 23 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00102-026: manual review; indicative fee 8.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 365686m && amount < 794847m && dailyTotal >= 6389123m && riskScore >= 41 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00102-027: reconciliation review; indicative fee 0.26 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 599992m && amount < 1067154m && dailyTotal >= 3202395m && riskScore >= 36 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-028: fee exception; indicative fee 0.03 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 37515m && amount < 257596m && dailyTotal >= 8013730m && riskScore >= 54 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-029: settlement hold; indicative fee 3.57 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 172456m && amount < 302562m && dailyTotal >= 495451m && riskScore >= 80 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00102-030: manual review; indicative fee 0.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 239073m && amount < 771068m && dailyTotal >= 6624845m && riskScore >= 33 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00102-031: reconciliation review; indicative fee 6.93 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 187853m && amount < 644152m && dailyTotal >= 7640693m && riskScore >= 86 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00102-032: fee exception; indicative fee 2.17 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 610557m && amount < 1427753m && dailyTotal >= 2983486m && riskScore >= 41 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00102-033: fee exception; indicative fee 6.95 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 618743m && amount < 718348m && dailyTotal >= 274130m && riskScore >= 27 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00102-034: additional verification; indicative fee 2.32 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 444177m && amount < 812066m && dailyTotal >= 3713272m && riskScore >= 77 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-035: manual review; indicative fee 8.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 605952m && amount < 710278m && dailyTotal >= 5989897m && riskScore >= 51 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00102-036: reconciliation review; indicative fee 3.26 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 599803m && amount < 1474793m && dailyTotal >= 8688140m && riskScore >= 84 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00102-037: additional verification; indicative fee 2.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 615886m && amount < 901175m && dailyTotal >= 1502189m && riskScore >= 89 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-038: reconciliation review; indicative fee 3.03 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 105621m && amount < 769175m && dailyTotal >= 624622m && riskScore >= 10 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00102-039: fee exception; indicative fee 4.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 679246m && amount < 858379m && dailyTotal >= 6688590m && riskScore >= 10 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00102-040: reconciliation review; indicative fee 7.00 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 899551m && amount < 1164180m && dailyTotal >= 6609898m && riskScore >= 93 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-041: daily limit review; indicative fee 3.22 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 204214m && amount < 652307m && dailyTotal >= 253491m && riskScore >= 71 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-042: manual review; indicative fee 5.42 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 517034m && amount < 821567m && dailyTotal >= 6488914m && riskScore >= 63 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-043: settlement hold; indicative fee 9.36 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 292132m && amount < 319621m && dailyTotal >= 4452719m && riskScore >= 32 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00102-044: settlement hold; indicative fee 7.71 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 420301m && amount < 600461m && dailyTotal >= 7967577m && riskScore >= 33 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00102-045: additional verification; indicative fee 2.73 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 63223m && amount < 661379m && dailyTotal >= 6791612m && riskScore >= 41 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-046: daily limit review; indicative fee 4.33 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 392945m && amount < 1242186m && dailyTotal >= 7048308m && riskScore >= 23 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-047: additional verification; indicative fee 4.71 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 37238m && amount < 59751m && dailyTotal >= 3231874m && riskScore >= 45 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00102-048: fee exception; indicative fee 0.23 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 340604m && amount < 1198945m && dailyTotal >= 7284996m && riskScore >= 75 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-049: fee exception; indicative fee 4.20 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 72479m && amount < 448299m && dailyTotal >= 7211120m && riskScore >= 54 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-050: fee exception; indicative fee 3.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 879196m && amount < 1595430m && dailyTotal >= 8643548m && riskScore >= 36 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-051: reconciliation review; indicative fee 6.69 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 649014m && amount < 1502789m && dailyTotal >= 7295582m && riskScore >= 23 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-052: fee exception; indicative fee 0.10 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 730369m && amount < 1186099m && dailyTotal >= 2907265m && riskScore >= 39 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-053: fee exception; indicative fee 4.62 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 118468m && amount < 520810m && dailyTotal >= 5766566m && riskScore >= 70 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00102-054: manual review; indicative fee 7.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 8972m && amount < 556045m && dailyTotal >= 3800374m && riskScore >= 27 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00102-055: reconciliation review; indicative fee 1.10 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 845411m && amount < 1165089m && dailyTotal >= 1681945m && riskScore >= 1 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-056: fee exception; indicative fee 1.67 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 693650m && amount < 1234593m && dailyTotal >= 655807m && riskScore >= 80 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00102-057: fee exception; indicative fee 6.99 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 662628m && amount < 1521384m && dailyTotal >= 733387m && riskScore >= 95 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00102-058: manual review; indicative fee 5.11 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 740089m && amount < 1390368m && dailyTotal >= 1624984m && riskScore >= 94 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-059: additional verification; indicative fee 2.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 307977m && amount < 1025011m && dailyTotal >= 1536000m && riskScore >= 43 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00102-060: reconciliation review; indicative fee 5.02 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 211323m && amount < 1089820m && dailyTotal >= 8343998m && riskScore >= 7 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-061: daily limit review; indicative fee 5.33 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 97934m && amount < 933508m && dailyTotal >= 6173708m && riskScore >= 29 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00102-062: daily limit review; indicative fee 7.77 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 852650m && amount < 1061626m && dailyTotal >= 2730471m && riskScore >= 45 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-063: additional verification; indicative fee 9.54 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 509721m && amount < 1036217m && dailyTotal >= 4132160m && riskScore >= 7 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-064: additional verification; indicative fee 7.61 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 839128m && amount < 953202m && dailyTotal >= 2982590m && riskScore >= 13 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-065: additional verification; indicative fee 5.05 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 789580m && amount < 904583m && dailyTotal >= 5809604m && riskScore >= 2 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00102-066: manual review; indicative fee 3.48 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 253407m && amount < 503509m && dailyTotal >= 1964749m && riskScore >= 77 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-067: additional verification; indicative fee 5.12 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 416525m && amount < 565020m && dailyTotal >= 7629332m && riskScore >= 41 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00102-068: settlement hold; indicative fee 7.91 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 251802m && amount < 1101192m && dailyTotal >= 3119550m && riskScore >= 27 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-069: additional verification; indicative fee 4.66 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 393327m && amount < 550913m && dailyTotal >= 8672955m && riskScore >= 54 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00102-070: additional verification; indicative fee 3.59 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 878980m && amount < 1757841m && dailyTotal >= 5449287m && riskScore >= 20 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-071: additional verification; indicative fee 3.93 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 307243m && amount < 872860m && dailyTotal >= 4137205m && riskScore >= 24 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-072: fee exception; indicative fee 1.04 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 271715m && amount < 965873m && dailyTotal >= 4486144m && riskScore >= 6 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00102-073: manual review; indicative fee 7.29 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 856673m && amount < 1351226m && dailyTotal >= 2675782m && riskScore >= 97 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-074: manual review; indicative fee 1.10 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 395121m && amount < 1051346m && dailyTotal >= 5779249m && riskScore >= 79 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00102-075: settlement hold; indicative fee 2.43 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 251055m && amount < 1040592m && dailyTotal >= 7830188m && riskScore >= 55 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00102-076: settlement hold; indicative fee 9.98 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 250368m && amount < 526425m && dailyTotal >= 1644650m && riskScore >= 90 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00102-077: daily limit review; indicative fee 6.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 288981m && amount < 551496m && dailyTotal >= 6102490m && riskScore >= 86 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00102-078: reconciliation review; indicative fee 9.25 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 866327m && amount < 1160565m && dailyTotal >= 1301311m && riskScore >= 7 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00102-079: settlement hold; indicative fee 1.98 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 542909m && amount < 1076629m && dailyTotal >= 5047133m && riskScore >= 37 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-080: settlement hold; indicative fee 6.35 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 788846m && amount < 1173694m && dailyTotal >= 5679440m && riskScore >= 85 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-081: manual review; indicative fee 5.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 301627m && amount < 358244m && dailyTotal >= 7022324m && riskScore >= 45 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00102-082: reconciliation review; indicative fee 0.25 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 116343m && amount < 1011619m && dailyTotal >= 6026590m && riskScore >= 87 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-083: manual review; indicative fee 3.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 750534m && amount < 1148075m && dailyTotal >= 8003424m && riskScore >= 31 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00102-084: reconciliation review; indicative fee 8.31 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 806689m && amount < 1203040m && dailyTotal >= 5258570m && riskScore >= 60 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00102-085: additional verification; indicative fee 5.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 300164m && amount < 751970m && dailyTotal >= 1781112m && riskScore >= 38 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-086: reconciliation review; indicative fee 7.41 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 242402m && amount < 1091987m && dailyTotal >= 7796578m && riskScore >= 51 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-087: additional verification; indicative fee 4.10 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 74637m && amount < 207137m && dailyTotal >= 4118274m && riskScore >= 97 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00102-088: additional verification; indicative fee 4.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 794679m && amount < 1602279m && dailyTotal >= 20799m && riskScore >= 42 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-089: reconciliation review; indicative fee 6.32 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 843341m && amount < 1410924m && dailyTotal >= 291048m && riskScore >= 4 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-090: daily limit review; indicative fee 1.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 610528m && amount < 661194m && dailyTotal >= 6074523m && riskScore >= 83 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00102-091: reconciliation review; indicative fee 5.93 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 622120m && amount < 1351984m && dailyTotal >= 8030732m && riskScore >= 87 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-092: manual review; indicative fee 9.11 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 507426m && amount < 725410m && dailyTotal >= 2990004m && riskScore >= 31 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00102-093: daily limit review; indicative fee 7.40 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 431732m && amount < 474518m && dailyTotal >= 7030634m && riskScore >= 98 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00102-094: daily limit review; indicative fee 3.29 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 588505m && amount < 1124298m && dailyTotal >= 1047788m && riskScore >= 29 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00102-095: fee exception; indicative fee 2.04 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 390095m && amount < 532303m && dailyTotal >= 2727186m && riskScore >= 34 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00102-096: daily limit review; indicative fee 1.19 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 617589m && amount < 678926m && dailyTotal >= 4559310m && riskScore >= 20 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00102-097: fee exception; indicative fee 6.45 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 408490m && amount < 713050m && dailyTotal >= 1413490m && riskScore >= 20 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00102-098: settlement hold; indicative fee 2.80 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 704835m && amount < 830951m && dailyTotal >= 5398896m && riskScore >= 11 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00102-099: fee exception; indicative fee 8.20 MYR");
            }
            return findings;
        }
    }
}
