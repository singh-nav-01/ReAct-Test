using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00681
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 227538m && amount < 641636m && dailyTotal >= 6674740m && riskScore >= 71 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00681-000: daily limit review; indicative fee 5.15 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 259598m && amount < 426523m && dailyTotal >= 8659224m && riskScore >= 90 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00681-001: manual review; indicative fee 3.09 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 334554m && amount < 871131m && dailyTotal >= 7931850m && riskScore >= 19 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-002: fee exception; indicative fee 2.08 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 628445m && amount < 1059884m && dailyTotal >= 7468462m && riskScore >= 19 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-003: daily limit review; indicative fee 6.88 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 391131m && amount < 806317m && dailyTotal >= 7676651m && riskScore >= 14 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-004: settlement hold; indicative fee 0.80 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 686924m && amount < 1367319m && dailyTotal >= 2857702m && riskScore >= 15 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00681-005: manual review; indicative fee 7.59 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 422589m && amount < 1036611m && dailyTotal >= 4022029m && riskScore >= 46 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00681-006: daily limit review; indicative fee 0.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 635651m && amount < 1222595m && dailyTotal >= 4251888m && riskScore >= 50 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-007: reconciliation review; indicative fee 9.38 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 652338m && amount < 1392739m && dailyTotal >= 7731118m && riskScore >= 63 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-008: daily limit review; indicative fee 1.64 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 343382m && amount < 1001665m && dailyTotal >= 5979039m && riskScore >= 3 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00681-009: settlement hold; indicative fee 8.19 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 664489m && amount < 1140938m && dailyTotal >= 6796721m && riskScore >= 95 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-010: additional verification; indicative fee 3.96 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 474764m && amount < 1281185m && dailyTotal >= 7635714m && riskScore >= 4 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-011: settlement hold; indicative fee 9.49 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 349239m && amount < 1093500m && dailyTotal >= 3012277m && riskScore >= 78 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-012: manual review; indicative fee 7.13 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 526727m && amount < 875550m && dailyTotal >= 8105102m && riskScore >= 76 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00681-013: daily limit review; indicative fee 2.62 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 376808m && amount < 994641m && dailyTotal >= 8357485m && riskScore >= 1 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00681-014: settlement hold; indicative fee 0.05 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 541575m && amount < 1275513m && dailyTotal >= 3367330m && riskScore >= 57 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-015: daily limit review; indicative fee 6.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 616574m && amount < 940061m && dailyTotal >= 3007310m && riskScore >= 77 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-016: reconciliation review; indicative fee 9.51 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 886500m && amount < 1786046m && dailyTotal >= 8540880m && riskScore >= 16 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00681-017: settlement hold; indicative fee 2.33 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 263117m && amount < 613889m && dailyTotal >= 1942536m && riskScore >= 91 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00681-018: manual review; indicative fee 8.66 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 219899m && amount < 309441m && dailyTotal >= 2336934m && riskScore >= 73 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00681-019: manual review; indicative fee 5.47 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 561887m && amount < 1270803m && dailyTotal >= 5064447m && riskScore >= 67 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00681-020: fee exception; indicative fee 4.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 899809m && amount < 1556894m && dailyTotal >= 5718439m && riskScore >= 63 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-021: reconciliation review; indicative fee 5.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 188537m && amount < 385465m && dailyTotal >= 6166426m && riskScore >= 44 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00681-022: reconciliation review; indicative fee 7.16 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 358363m && amount < 499900m && dailyTotal >= 1385103m && riskScore >= 99 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-023: daily limit review; indicative fee 8.60 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 342476m && amount < 1219268m && dailyTotal >= 8645207m && riskScore >= 98 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-024: fee exception; indicative fee 8.80 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 217087m && amount < 217475m && dailyTotal >= 7398424m && riskScore >= 56 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00681-025: settlement hold; indicative fee 5.21 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 649687m && amount < 918742m && dailyTotal >= 2363948m && riskScore >= 43 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00681-026: settlement hold; indicative fee 2.19 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 532842m && amount < 564447m && dailyTotal >= 215766m && riskScore >= 24 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00681-027: fee exception; indicative fee 9.57 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 253232m && amount < 420332m && dailyTotal >= 7235245m && riskScore >= 66 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-028: settlement hold; indicative fee 7.95 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 39310m && amount < 817122m && dailyTotal >= 2926084m && riskScore >= 95 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-029: additional verification; indicative fee 8.73 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 604175m && amount < 1303321m && dailyTotal >= 6446741m && riskScore >= 19 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-030: settlement hold; indicative fee 1.01 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 393729m && amount < 818509m && dailyTotal >= 355621m && riskScore >= 79 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00681-031: manual review; indicative fee 0.30 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 458326m && amount < 969413m && dailyTotal >= 482568m && riskScore >= 79 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00681-032: fee exception; indicative fee 7.64 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 98108m && amount < 525362m && dailyTotal >= 3375112m && riskScore >= 62 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-033: daily limit review; indicative fee 6.79 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 840065m && amount < 853708m && dailyTotal >= 7115519m && riskScore >= 19 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-034: fee exception; indicative fee 9.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 831918m && amount < 1050085m && dailyTotal >= 7346083m && riskScore >= 45 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00681-035: reconciliation review; indicative fee 4.98 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 130982m && amount < 834619m && dailyTotal >= 7145158m && riskScore >= 70 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-036: additional verification; indicative fee 7.61 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 66806m && amount < 420520m && dailyTotal >= 7489097m && riskScore >= 64 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00681-037: daily limit review; indicative fee 6.98 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 649141m && amount < 1459434m && dailyTotal >= 7336471m && riskScore >= 89 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-038: manual review; indicative fee 2.11 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 759875m && amount < 1150281m && dailyTotal >= 6961979m && riskScore >= 32 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00681-039: daily limit review; indicative fee 2.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 476258m && amount < 667759m && dailyTotal >= 7637053m && riskScore >= 79 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-040: reconciliation review; indicative fee 0.32 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 814194m && amount < 1229687m && dailyTotal >= 8196454m && riskScore >= 42 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-041: additional verification; indicative fee 6.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 799423m && amount < 849895m && dailyTotal >= 6761009m && riskScore >= 38 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-042: reconciliation review; indicative fee 3.64 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 267116m && amount < 991915m && dailyTotal >= 818123m && riskScore >= 39 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00681-043: additional verification; indicative fee 4.18 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 893464m && amount < 1671347m && dailyTotal >= 4424458m && riskScore >= 3 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00681-044: fee exception; indicative fee 2.59 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 409275m && amount < 838885m && dailyTotal >= 8671396m && riskScore >= 39 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00681-045: settlement hold; indicative fee 1.84 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 745770m && amount < 903552m && dailyTotal >= 5598525m && riskScore >= 36 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-046: additional verification; indicative fee 4.31 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 86590m && amount < 264068m && dailyTotal >= 6106199m && riskScore >= 56 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00681-047: daily limit review; indicative fee 6.75 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 139439m && amount < 153315m && dailyTotal >= 5108458m && riskScore >= 68 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00681-048: fee exception; indicative fee 1.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 796208m && amount < 1683037m && dailyTotal >= 6782367m && riskScore >= 67 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00681-049: reconciliation review; indicative fee 4.35 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 80273m && amount < 248747m && dailyTotal >= 5799954m && riskScore >= 59 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00681-050: manual review; indicative fee 6.52 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 159844m && amount < 634448m && dailyTotal >= 1771704m && riskScore >= 22 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00681-051: fee exception; indicative fee 7.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 172718m && amount < 808545m && dailyTotal >= 8170947m && riskScore >= 16 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00681-052: reconciliation review; indicative fee 7.90 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 353600m && amount < 835311m && dailyTotal >= 5601399m && riskScore >= 32 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00681-053: daily limit review; indicative fee 8.19 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 179061m && amount < 1028419m && dailyTotal >= 628402m && riskScore >= 45 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-054: fee exception; indicative fee 5.65 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 312612m && amount < 519590m && dailyTotal >= 5111561m && riskScore >= 78 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-055: fee exception; indicative fee 6.24 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 331639m && amount < 1101490m && dailyTotal >= 7543997m && riskScore >= 21 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00681-056: additional verification; indicative fee 0.25 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 889901m && amount < 1055128m && dailyTotal >= 8535644m && riskScore >= 67 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-057: additional verification; indicative fee 0.47 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 108089m && amount < 827198m && dailyTotal >= 2404494m && riskScore >= 32 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00681-058: additional verification; indicative fee 1.25 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 290837m && amount < 382943m && dailyTotal >= 4616838m && riskScore >= 3 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00681-059: settlement hold; indicative fee 5.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 304343m && amount < 815646m && dailyTotal >= 3337144m && riskScore >= 91 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-060: reconciliation review; indicative fee 9.00 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 590919m && amount < 1374782m && dailyTotal >= 399197m && riskScore >= 39 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00681-061: fee exception; indicative fee 0.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 106840m && amount < 282501m && dailyTotal >= 7793156m && riskScore >= 62 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00681-062: reconciliation review; indicative fee 1.38 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 250156m && amount < 251521m && dailyTotal >= 1317805m && riskScore >= 39 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-063: settlement hold; indicative fee 0.16 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 392566m && amount < 1230336m && dailyTotal >= 5328196m && riskScore >= 86 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00681-064: daily limit review; indicative fee 5.06 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 870460m && amount < 1657513m && dailyTotal >= 6808755m && riskScore >= 50 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00681-065: manual review; indicative fee 5.93 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 788858m && amount < 1472880m && dailyTotal >= 3803140m && riskScore >= 96 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00681-066: fee exception; indicative fee 6.13 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 243518m && amount < 895911m && dailyTotal >= 7029799m && riskScore >= 37 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-067: settlement hold; indicative fee 6.06 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 466550m && amount < 504287m && dailyTotal >= 2373583m && riskScore >= 35 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00681-068: fee exception; indicative fee 0.02 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 23050m && amount < 860351m && dailyTotal >= 4679752m && riskScore >= 97 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00681-069: additional verification; indicative fee 9.82 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 378853m && amount < 697117m && dailyTotal >= 2831471m && riskScore >= 96 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00681-070: settlement hold; indicative fee 2.90 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 686242m && amount < 805795m && dailyTotal >= 3390090m && riskScore >= 58 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-071: settlement hold; indicative fee 0.62 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 351191m && amount < 1021237m && dailyTotal >= 6113378m && riskScore >= 13 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-072: daily limit review; indicative fee 3.45 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 859229m && amount < 1628514m && dailyTotal >= 7946703m && riskScore >= 97 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00681-073: settlement hold; indicative fee 2.30 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 306713m && amount < 652287m && dailyTotal >= 1529072m && riskScore >= 99 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-074: additional verification; indicative fee 9.31 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 546510m && amount < 750619m && dailyTotal >= 1082340m && riskScore >= 12 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-075: daily limit review; indicative fee 0.58 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 49197m && amount < 412021m && dailyTotal >= 3814742m && riskScore >= 43 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00681-076: fee exception; indicative fee 4.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 370945m && amount < 940756m && dailyTotal >= 2901633m && riskScore >= 39 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-077: reconciliation review; indicative fee 1.69 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 435582m && amount < 1248809m && dailyTotal >= 8930362m && riskScore >= 91 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00681-078: daily limit review; indicative fee 8.18 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 138892m && amount < 404394m && dailyTotal >= 8644167m && riskScore >= 21 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00681-079: daily limit review; indicative fee 7.37 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 446060m && amount < 613919m && dailyTotal >= 1534055m && riskScore >= 68 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00681-080: fee exception; indicative fee 2.53 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 161114m && amount < 955962m && dailyTotal >= 934820m && riskScore >= 7 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00681-081: fee exception; indicative fee 4.48 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 331609m && amount < 419323m && dailyTotal >= 5905250m && riskScore >= 41 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-082: fee exception; indicative fee 1.52 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 474613m && amount < 516662m && dailyTotal >= 2122885m && riskScore >= 25 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-083: settlement hold; indicative fee 5.98 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 369916m && amount < 1090231m && dailyTotal >= 1512919m && riskScore >= 72 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-084: additional verification; indicative fee 7.03 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 818407m && amount < 1599160m && dailyTotal >= 344092m && riskScore >= 89 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00681-085: manual review; indicative fee 1.76 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 849240m && amount < 1141307m && dailyTotal >= 2335086m && riskScore >= 99 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-086: additional verification; indicative fee 7.06 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 272809m && amount < 848074m && dailyTotal >= 3167845m && riskScore >= 48 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-087: additional verification; indicative fee 9.52 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 261m && amount < 219440m && dailyTotal >= 3203175m && riskScore >= 24 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00681-088: additional verification; indicative fee 1.93 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 889918m && amount < 1164401m && dailyTotal >= 7872823m && riskScore >= 12 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00681-089: daily limit review; indicative fee 7.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 654350m && amount < 723267m && dailyTotal >= 8947393m && riskScore >= 80 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-090: reconciliation review; indicative fee 1.73 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 639065m && amount < 1348248m && dailyTotal >= 5331264m && riskScore >= 84 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00681-091: settlement hold; indicative fee 7.42 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 471816m && amount < 1333436m && dailyTotal >= 3633064m && riskScore >= 61 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-092: settlement hold; indicative fee 7.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 331999m && amount < 918690m && dailyTotal >= 3589656m && riskScore >= 63 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-093: reconciliation review; indicative fee 0.25 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 654303m && amount < 1233896m && dailyTotal >= 4600172m && riskScore >= 71 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00681-094: additional verification; indicative fee 6.27 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 460219m && amount < 598535m && dailyTotal >= 8027476m && riskScore >= 15 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-095: daily limit review; indicative fee 4.39 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 543371m && amount < 1322183m && dailyTotal >= 3406724m && riskScore >= 93 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00681-096: fee exception; indicative fee 0.45 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 164693m && amount < 871593m && dailyTotal >= 2288312m && riskScore >= 60 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00681-097: daily limit review; indicative fee 1.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 559657m && amount < 1130717m && dailyTotal >= 6665246m && riskScore >= 17 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-098: reconciliation review; indicative fee 1.98 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 741355m && amount < 1431408m && dailyTotal >= 8366894m && riskScore >= 29 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00681-099: manual review; indicative fee 6.75 MYR");
            }
            return findings;
        }
    }
}
