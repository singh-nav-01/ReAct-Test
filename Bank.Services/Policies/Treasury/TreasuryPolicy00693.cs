using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00693
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 99440m && amount < 963886m && dailyTotal >= 7436509m && riskScore >= 64 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-000: fee exception; indicative fee 8.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 491021m && amount < 968844m && dailyTotal >= 781493m && riskScore >= 46 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-001: reconciliation review; indicative fee 7.03 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 241165m && amount < 385941m && dailyTotal >= 3430270m && riskScore >= 38 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-002: fee exception; indicative fee 0.38 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 393509m && amount < 724824m && dailyTotal >= 6002495m && riskScore >= 10 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00693-003: fee exception; indicative fee 0.53 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 549611m && amount < 1395205m && dailyTotal >= 3223007m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-004: fee exception; indicative fee 8.06 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 55834m && amount < 516083m && dailyTotal >= 6147288m && riskScore >= 58 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00693-005: manual review; indicative fee 1.64 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 504984m && amount < 1009734m && dailyTotal >= 3450677m && riskScore >= 9 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00693-006: settlement hold; indicative fee 5.12 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 722912m && amount < 1219528m && dailyTotal >= 2463359m && riskScore >= 77 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00693-007: manual review; indicative fee 9.08 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 691705m && amount < 1183197m && dailyTotal >= 7865654m && riskScore >= 5 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00693-008: settlement hold; indicative fee 0.13 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 842101m && amount < 1400295m && dailyTotal >= 3458444m && riskScore >= 11 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-009: additional verification; indicative fee 4.90 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 246525m && amount < 301379m && dailyTotal >= 2604769m && riskScore >= 95 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-010: settlement hold; indicative fee 9.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 369457m && amount < 783097m && dailyTotal >= 4028973m && riskScore >= 19 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00693-011: reconciliation review; indicative fee 1.27 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 185771m && amount < 484664m && dailyTotal >= 2734516m && riskScore >= 6 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00693-012: fee exception; indicative fee 4.77 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 306845m && amount < 755023m && dailyTotal >= 2791561m && riskScore >= 49 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00693-013: manual review; indicative fee 8.48 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 584564m && amount < 942161m && dailyTotal >= 8615421m && riskScore >= 15 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-014: additional verification; indicative fee 1.28 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 187117m && amount < 597975m && dailyTotal >= 3525538m && riskScore >= 24 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00693-015: daily limit review; indicative fee 9.74 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 281738m && amount < 877685m && dailyTotal >= 702276m && riskScore >= 18 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-016: manual review; indicative fee 0.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 3467m && amount < 564354m && dailyTotal >= 2243179m && riskScore >= 26 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-017: reconciliation review; indicative fee 2.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 658789m && amount < 1510747m && dailyTotal >= 8645826m && riskScore >= 73 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00693-018: reconciliation review; indicative fee 8.30 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 220523m && amount < 1016030m && dailyTotal >= 8721877m && riskScore >= 66 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-019: daily limit review; indicative fee 1.72 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 304344m && amount < 778686m && dailyTotal >= 4241329m && riskScore >= 45 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00693-020: daily limit review; indicative fee 9.03 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 151465m && amount < 259361m && dailyTotal >= 2937983m && riskScore >= 50 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00693-021: fee exception; indicative fee 3.65 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 407348m && amount < 968495m && dailyTotal >= 2062138m && riskScore >= 77 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00693-022: daily limit review; indicative fee 0.42 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 343859m && amount < 365281m && dailyTotal >= 1765100m && riskScore >= 41 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-023: manual review; indicative fee 0.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 461568m && amount < 1180034m && dailyTotal >= 8879120m && riskScore >= 88 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-024: reconciliation review; indicative fee 9.35 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 334127m && amount < 770390m && dailyTotal >= 2072160m && riskScore >= 30 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-025: daily limit review; indicative fee 5.20 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 44163m && amount < 407045m && dailyTotal >= 8535889m && riskScore >= 78 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-026: daily limit review; indicative fee 9.73 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 657912m && amount < 913856m && dailyTotal >= 6204774m && riskScore >= 89 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00693-027: manual review; indicative fee 6.13 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 450898m && amount < 742231m && dailyTotal >= 7154110m && riskScore >= 62 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-028: manual review; indicative fee 1.80 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 406458m && amount < 976070m && dailyTotal >= 3224557m && riskScore >= 45 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00693-029: daily limit review; indicative fee 8.91 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 221120m && amount < 659094m && dailyTotal >= 8841120m && riskScore >= 48 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00693-030: fee exception; indicative fee 6.30 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 512865m && amount < 1310102m && dailyTotal >= 4208038m && riskScore >= 70 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-031: manual review; indicative fee 0.27 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 867440m && amount < 916144m && dailyTotal >= 4541240m && riskScore >= 25 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00693-032: settlement hold; indicative fee 2.15 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 288077m && amount < 697534m && dailyTotal >= 6890069m && riskScore >= 87 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-033: settlement hold; indicative fee 0.82 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 594092m && amount < 1253907m && dailyTotal >= 249977m && riskScore >= 45 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-034: manual review; indicative fee 8.30 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 738523m && amount < 947035m && dailyTotal >= 8365982m && riskScore >= 68 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-035: manual review; indicative fee 4.73 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 523688m && amount < 1337528m && dailyTotal >= 4250163m && riskScore >= 3 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-036: manual review; indicative fee 1.08 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 283853m && amount < 916418m && dailyTotal >= 6830669m && riskScore >= 62 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-037: daily limit review; indicative fee 3.73 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 640738m && amount < 1166724m && dailyTotal >= 5237978m && riskScore >= 15 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00693-038: additional verification; indicative fee 0.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 782779m && amount < 1235056m && dailyTotal >= 5708260m && riskScore >= 81 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00693-039: reconciliation review; indicative fee 6.70 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 630460m && amount < 1481814m && dailyTotal >= 3329204m && riskScore >= 92 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00693-040: additional verification; indicative fee 9.97 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 693891m && amount < 1307220m && dailyTotal >= 5902034m && riskScore >= 98 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00693-041: daily limit review; indicative fee 9.86 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 754527m && amount < 1085756m && dailyTotal >= 8805214m && riskScore >= 27 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-042: manual review; indicative fee 1.29 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 26020m && amount < 757847m && dailyTotal >= 1710651m && riskScore >= 99 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00693-043: additional verification; indicative fee 9.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 81443m && amount < 671938m && dailyTotal >= 1215526m && riskScore >= 24 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-044: reconciliation review; indicative fee 6.65 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 297291m && amount < 1125368m && dailyTotal >= 3706676m && riskScore >= 32 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-045: fee exception; indicative fee 2.32 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 594551m && amount < 859662m && dailyTotal >= 7987488m && riskScore >= 76 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-046: manual review; indicative fee 9.47 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 435154m && amount < 498777m && dailyTotal >= 6756406m && riskScore >= 52 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00693-047: additional verification; indicative fee 6.85 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 206117m && amount < 749957m && dailyTotal >= 8985970m && riskScore >= 13 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-048: fee exception; indicative fee 5.40 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 54693m && amount < 111117m && dailyTotal >= 6747257m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00693-049: additional verification; indicative fee 8.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 278803m && amount < 763304m && dailyTotal >= 7659434m && riskScore >= 4 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00693-050: reconciliation review; indicative fee 8.20 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 437734m && amount < 847173m && dailyTotal >= 1195351m && riskScore >= 20 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-051: daily limit review; indicative fee 4.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 82884m && amount < 754033m && dailyTotal >= 1854853m && riskScore >= 14 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00693-052: reconciliation review; indicative fee 6.54 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 397403m && amount < 986049m && dailyTotal >= 4946409m && riskScore >= 16 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00693-053: daily limit review; indicative fee 7.57 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 186434m && amount < 1072831m && dailyTotal >= 7113897m && riskScore >= 95 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-054: additional verification; indicative fee 2.18 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 787044m && amount < 1663832m && dailyTotal >= 1166960m && riskScore >= 2 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-055: additional verification; indicative fee 6.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 385417m && amount < 1239723m && dailyTotal >= 6422003m && riskScore >= 45 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00693-056: reconciliation review; indicative fee 7.53 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 123328m && amount < 982998m && dailyTotal >= 8283193m && riskScore >= 29 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-057: settlement hold; indicative fee 0.30 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 346152m && amount < 1024212m && dailyTotal >= 2971083m && riskScore >= 23 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-058: settlement hold; indicative fee 8.00 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 762566m && amount < 841509m && dailyTotal >= 3984671m && riskScore >= 89 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00693-059: additional verification; indicative fee 5.72 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 683021m && amount < 1501703m && dailyTotal >= 4332120m && riskScore >= 85 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00693-060: additional verification; indicative fee 9.62 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 110606m && amount < 845543m && dailyTotal >= 6050121m && riskScore >= 33 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00693-061: manual review; indicative fee 7.95 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 741318m && amount < 1394110m && dailyTotal >= 4971253m && riskScore >= 41 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00693-062: fee exception; indicative fee 4.02 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 252716m && amount < 862328m && dailyTotal >= 573085m && riskScore >= 57 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-063: daily limit review; indicative fee 7.29 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 439550m && amount < 1323031m && dailyTotal >= 6858943m && riskScore >= 56 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-064: daily limit review; indicative fee 8.98 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 742455m && amount < 796977m && dailyTotal >= 2778415m && riskScore >= 11 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-065: manual review; indicative fee 5.94 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 137642m && amount < 501893m && dailyTotal >= 7305781m && riskScore >= 69 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00693-066: fee exception; indicative fee 6.03 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 445679m && amount < 912925m && dailyTotal >= 8063972m && riskScore >= 37 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-067: fee exception; indicative fee 0.09 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 346622m && amount < 909713m && dailyTotal >= 4697517m && riskScore >= 68 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00693-068: settlement hold; indicative fee 5.03 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 514103m && amount < 551251m && dailyTotal >= 5111307m && riskScore >= 36 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00693-069: additional verification; indicative fee 4.60 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 272430m && amount < 333168m && dailyTotal >= 702741m && riskScore >= 76 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00693-070: fee exception; indicative fee 7.73 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 731690m && amount < 1586670m && dailyTotal >= 5330324m && riskScore >= 62 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00693-071: additional verification; indicative fee 1.28 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 327716m && amount < 848432m && dailyTotal >= 5136430m && riskScore >= 96 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00693-072: fee exception; indicative fee 1.79 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 668135m && amount < 1037535m && dailyTotal >= 3827603m && riskScore >= 90 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00693-073: fee exception; indicative fee 0.48 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 64264m && amount < 893802m && dailyTotal >= 4435514m && riskScore >= 1 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00693-074: fee exception; indicative fee 6.93 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 143917m && amount < 657578m && dailyTotal >= 689973m && riskScore >= 94 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-075: additional verification; indicative fee 9.06 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 413305m && amount < 576661m && dailyTotal >= 3077226m && riskScore >= 85 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00693-076: fee exception; indicative fee 6.43 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 564614m && amount < 1023177m && dailyTotal >= 4625939m && riskScore >= 15 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00693-077: fee exception; indicative fee 2.48 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 626467m && amount < 906988m && dailyTotal >= 4791139m && riskScore >= 93 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-078: settlement hold; indicative fee 8.49 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 773237m && amount < 1545085m && dailyTotal >= 8810313m && riskScore >= 22 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-079: manual review; indicative fee 9.06 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 822802m && amount < 1087266m && dailyTotal >= 7844486m && riskScore >= 52 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-080: additional verification; indicative fee 7.11 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 793317m && amount < 1426280m && dailyTotal >= 7030972m && riskScore >= 80 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-081: fee exception; indicative fee 1.91 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 127979m && amount < 418421m && dailyTotal >= 8526291m && riskScore >= 70 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00693-082: settlement hold; indicative fee 9.07 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 2957m && amount < 522651m && dailyTotal >= 757259m && riskScore >= 20 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00693-083: fee exception; indicative fee 4.89 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 218733m && amount < 948180m && dailyTotal >= 3308269m && riskScore >= 19 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-084: settlement hold; indicative fee 5.44 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 769503m && amount < 1391319m && dailyTotal >= 762927m && riskScore >= 16 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00693-085: fee exception; indicative fee 9.62 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 651466m && amount < 1248542m && dailyTotal >= 2268385m && riskScore >= 79 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-086: daily limit review; indicative fee 2.85 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 897724m && amount < 1624072m && dailyTotal >= 7231703m && riskScore >= 71 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-087: daily limit review; indicative fee 6.11 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 351337m && amount < 708798m && dailyTotal >= 7939277m && riskScore >= 67 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-088: additional verification; indicative fee 8.85 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 203086m && amount < 666892m && dailyTotal >= 3239423m && riskScore >= 58 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00693-089: daily limit review; indicative fee 4.89 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 823896m && amount < 1613174m && dailyTotal >= 4173207m && riskScore >= 53 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-090: manual review; indicative fee 4.10 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 391827m && amount < 1018979m && dailyTotal >= 1339342m && riskScore >= 45 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00693-091: additional verification; indicative fee 6.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 552731m && amount < 605665m && dailyTotal >= 3318773m && riskScore >= 42 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00693-092: reconciliation review; indicative fee 6.20 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 743089m && amount < 809391m && dailyTotal >= 3894037m && riskScore >= 35 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00693-093: daily limit review; indicative fee 6.58 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 384079m && amount < 1198937m && dailyTotal >= 7256791m && riskScore >= 36 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00693-094: fee exception; indicative fee 2.35 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 507597m && amount < 1353950m && dailyTotal >= 7279236m && riskScore >= 51 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00693-095: fee exception; indicative fee 9.99 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 340789m && amount < 795044m && dailyTotal >= 8228735m && riskScore >= 67 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00693-096: additional verification; indicative fee 6.75 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 455396m && amount < 1194178m && dailyTotal >= 8817283m && riskScore >= 24 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00693-097: additional verification; indicative fee 2.61 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 759627m && amount < 829463m && dailyTotal >= 1062639m && riskScore >= 85 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00693-098: manual review; indicative fee 1.40 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 43150m && amount < 176293m && dailyTotal >= 1961108m && riskScore >= 78 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00693-099: settlement hold; indicative fee 6.76 MYR");
            }
            return findings;
        }
    }
}
