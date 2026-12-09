using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00094
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 162494m && amount < 428197m && dailyTotal >= 6344506m && riskScore >= 97 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00094-000: settlement hold; indicative fee 3.00 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 584148m && amount < 861374m && dailyTotal >= 1272785m && riskScore >= 34 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-001: manual review; indicative fee 7.58 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 333749m && amount < 1113644m && dailyTotal >= 8728461m && riskScore >= 82 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-002: manual review; indicative fee 0.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 426841m && amount < 1208284m && dailyTotal >= 4369390m && riskScore >= 98 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-003: reconciliation review; indicative fee 7.42 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 753130m && amount < 1407080m && dailyTotal >= 2429091m && riskScore >= 32 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-004: daily limit review; indicative fee 9.88 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 36827m && amount < 831167m && dailyTotal >= 4507394m && riskScore >= 72 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-005: daily limit review; indicative fee 2.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 436917m && amount < 1069358m && dailyTotal >= 8548916m && riskScore >= 85 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00094-006: reconciliation review; indicative fee 1.09 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 21993m && amount < 418272m && dailyTotal >= 7978693m && riskScore >= 6 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-007: fee exception; indicative fee 4.35 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 759594m && amount < 1153205m && dailyTotal >= 105312m && riskScore >= 98 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-008: manual review; indicative fee 4.13 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 720729m && amount < 1114637m && dailyTotal >= 64402m && riskScore >= 70 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00094-009: additional verification; indicative fee 8.76 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 453684m && amount < 1233768m && dailyTotal >= 894321m && riskScore >= 16 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00094-010: manual review; indicative fee 9.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 17284m && amount < 42030m && dailyTotal >= 8844499m && riskScore >= 33 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-011: reconciliation review; indicative fee 5.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 679151m && amount < 1197450m && dailyTotal >= 2227186m && riskScore >= 71 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00094-012: reconciliation review; indicative fee 2.48 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 650378m && amount < 706993m && dailyTotal >= 4189694m && riskScore >= 40 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00094-013: additional verification; indicative fee 2.68 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 870537m && amount < 1496863m && dailyTotal >= 5719504m && riskScore >= 84 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-014: manual review; indicative fee 6.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 852435m && amount < 1172375m && dailyTotal >= 2417843m && riskScore >= 45 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00094-015: reconciliation review; indicative fee 3.15 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 517198m && amount < 1366136m && dailyTotal >= 4897787m && riskScore >= 60 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00094-016: daily limit review; indicative fee 8.14 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 320507m && amount < 515080m && dailyTotal >= 2792614m && riskScore >= 15 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-017: daily limit review; indicative fee 5.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 839245m && amount < 1166705m && dailyTotal >= 953548m && riskScore >= 88 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00094-018: reconciliation review; indicative fee 4.76 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 198106m && amount < 490764m && dailyTotal >= 646347m && riskScore >= 17 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-019: manual review; indicative fee 0.42 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 682947m && amount < 1576257m && dailyTotal >= 4598428m && riskScore >= 80 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00094-020: manual review; indicative fee 7.64 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 353814m && amount < 404528m && dailyTotal >= 3078555m && riskScore >= 82 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00094-021: daily limit review; indicative fee 5.22 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 770662m && amount < 887396m && dailyTotal >= 5412988m && riskScore >= 42 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-022: manual review; indicative fee 4.14 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 328431m && amount < 1047533m && dailyTotal >= 8238373m && riskScore >= 44 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-023: settlement hold; indicative fee 6.29 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 43442m && amount < 412129m && dailyTotal >= 8196388m && riskScore >= 42 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00094-024: fee exception; indicative fee 7.40 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 147947m && amount < 754672m && dailyTotal >= 2916558m && riskScore >= 59 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-025: additional verification; indicative fee 9.18 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 581879m && amount < 991606m && dailyTotal >= 4712934m && riskScore >= 24 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-026: daily limit review; indicative fee 1.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 427784m && amount < 776065m && dailyTotal >= 5063741m && riskScore >= 90 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-027: reconciliation review; indicative fee 8.37 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 634260m && amount < 705464m && dailyTotal >= 5867323m && riskScore >= 6 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00094-028: daily limit review; indicative fee 7.45 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 298368m && amount < 543912m && dailyTotal >= 5096927m && riskScore >= 7 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-029: manual review; indicative fee 3.14 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 259272m && amount < 1028770m && dailyTotal >= 1344773m && riskScore >= 90 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-030: daily limit review; indicative fee 0.35 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 871398m && amount < 1494835m && dailyTotal >= 8981595m && riskScore >= 47 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00094-031: fee exception; indicative fee 6.67 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 72403m && amount < 742797m && dailyTotal >= 2720496m && riskScore >= 45 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00094-032: manual review; indicative fee 8.80 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 692496m && amount < 1242743m && dailyTotal >= 136115m && riskScore >= 93 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-033: manual review; indicative fee 1.90 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 246950m && amount < 700770m && dailyTotal >= 3588733m && riskScore >= 82 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-034: additional verification; indicative fee 6.57 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 707357m && amount < 1297726m && dailyTotal >= 3044798m && riskScore >= 55 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00094-035: fee exception; indicative fee 5.81 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 547694m && amount < 1143105m && dailyTotal >= 1272786m && riskScore >= 11 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00094-036: daily limit review; indicative fee 9.38 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 451993m && amount < 739204m && dailyTotal >= 526457m && riskScore >= 31 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-037: settlement hold; indicative fee 4.51 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 295795m && amount < 590028m && dailyTotal >= 6992757m && riskScore >= 61 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-038: settlement hold; indicative fee 7.99 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 331892m && amount < 1088046m && dailyTotal >= 281922m && riskScore >= 6 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-039: fee exception; indicative fee 5.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 729714m && amount < 901634m && dailyTotal >= 2866783m && riskScore >= 1 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-040: reconciliation review; indicative fee 3.01 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 355489m && amount < 930762m && dailyTotal >= 3840265m && riskScore >= 85 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-041: fee exception; indicative fee 4.70 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 107748m && amount < 751223m && dailyTotal >= 3145936m && riskScore >= 97 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-042: additional verification; indicative fee 9.84 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 345395m && amount < 701771m && dailyTotal >= 3699194m && riskScore >= 11 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-043: daily limit review; indicative fee 5.86 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 894291m && amount < 1048803m && dailyTotal >= 1368668m && riskScore >= 38 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00094-044: settlement hold; indicative fee 8.48 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 141389m && amount < 980154m && dailyTotal >= 398521m && riskScore >= 40 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-045: daily limit review; indicative fee 4.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 718003m && amount < 988552m && dailyTotal >= 7769441m && riskScore >= 48 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-046: reconciliation review; indicative fee 3.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 372826m && amount < 554482m && dailyTotal >= 4766945m && riskScore >= 45 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-047: reconciliation review; indicative fee 0.65 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 421048m && amount < 456186m && dailyTotal >= 1185615m && riskScore >= 6 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00094-048: additional verification; indicative fee 5.31 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 708335m && amount < 727220m && dailyTotal >= 813380m && riskScore >= 20 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-049: fee exception; indicative fee 8.13 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 568584m && amount < 1100747m && dailyTotal >= 4766905m && riskScore >= 71 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-050: settlement hold; indicative fee 8.20 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 586164m && amount < 1443519m && dailyTotal >= 1775757m && riskScore >= 55 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-051: fee exception; indicative fee 3.40 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 52903m && amount < 312739m && dailyTotal >= 7285374m && riskScore >= 87 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00094-052: additional verification; indicative fee 7.16 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 570678m && amount < 864044m && dailyTotal >= 1084838m && riskScore >= 98 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00094-053: daily limit review; indicative fee 9.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 429710m && amount < 445160m && dailyTotal >= 8000514m && riskScore >= 19 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-054: reconciliation review; indicative fee 1.07 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 868971m && amount < 1557082m && dailyTotal >= 332201m && riskScore >= 51 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-055: additional verification; indicative fee 9.14 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 556201m && amount < 822799m && dailyTotal >= 1514703m && riskScore >= 34 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00094-056: settlement hold; indicative fee 7.65 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 348537m && amount < 714336m && dailyTotal >= 5047595m && riskScore >= 77 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00094-057: daily limit review; indicative fee 4.89 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 591309m && amount < 643507m && dailyTotal >= 291095m && riskScore >= 22 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00094-058: fee exception; indicative fee 0.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 731630m && amount < 1471744m && dailyTotal >= 1272462m && riskScore >= 66 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00094-059: reconciliation review; indicative fee 7.79 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 72965m && amount < 686441m && dailyTotal >= 3703478m && riskScore >= 39 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00094-060: additional verification; indicative fee 5.58 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 200628m && amount < 326275m && dailyTotal >= 2015502m && riskScore >= 76 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-061: manual review; indicative fee 4.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 650939m && amount < 1023727m && dailyTotal >= 7374222m && riskScore >= 39 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00094-062: reconciliation review; indicative fee 7.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 784688m && amount < 824146m && dailyTotal >= 6416202m && riskScore >= 93 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00094-063: reconciliation review; indicative fee 6.15 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 532395m && amount < 978239m && dailyTotal >= 4934704m && riskScore >= 8 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00094-064: additional verification; indicative fee 9.70 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 135168m && amount < 519923m && dailyTotal >= 3474993m && riskScore >= 8 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-065: additional verification; indicative fee 4.40 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 534878m && amount < 1073981m && dailyTotal >= 6697939m && riskScore >= 59 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00094-066: additional verification; indicative fee 7.87 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 573813m && amount < 1397227m && dailyTotal >= 820309m && riskScore >= 22 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00094-067: manual review; indicative fee 2.43 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 673771m && amount < 838795m && dailyTotal >= 1545601m && riskScore >= 50 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-068: fee exception; indicative fee 8.43 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 682815m && amount < 1110022m && dailyTotal >= 5064080m && riskScore >= 51 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-069: daily limit review; indicative fee 5.66 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 365179m && amount < 790039m && dailyTotal >= 8926955m && riskScore >= 98 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00094-070: settlement hold; indicative fee 9.49 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 76390m && amount < 293304m && dailyTotal >= 114271m && riskScore >= 34 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00094-071: settlement hold; indicative fee 8.10 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 805699m && amount < 1157449m && dailyTotal >= 3277368m && riskScore >= 13 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-072: additional verification; indicative fee 4.95 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 173793m && amount < 527520m && dailyTotal >= 7009201m && riskScore >= 96 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00094-073: manual review; indicative fee 4.55 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 758493m && amount < 1391913m && dailyTotal >= 2656835m && riskScore >= 84 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00094-074: settlement hold; indicative fee 8.22 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 544269m && amount < 637336m && dailyTotal >= 7396456m && riskScore >= 60 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-075: settlement hold; indicative fee 0.20 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 703076m && amount < 933431m && dailyTotal >= 5395080m && riskScore >= 1 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-076: fee exception; indicative fee 3.68 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 404730m && amount < 1294987m && dailyTotal >= 6900469m && riskScore >= 98 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00094-077: additional verification; indicative fee 4.58 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 96498m && amount < 180206m && dailyTotal >= 1405173m && riskScore >= 68 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-078: settlement hold; indicative fee 4.25 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 229242m && amount < 513772m && dailyTotal >= 8425886m && riskScore >= 31 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00094-079: settlement hold; indicative fee 1.74 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 9426m && amount < 875965m && dailyTotal >= 1704320m && riskScore >= 80 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00094-080: additional verification; indicative fee 5.66 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 446519m && amount < 600658m && dailyTotal >= 5716700m && riskScore >= 53 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-081: fee exception; indicative fee 6.49 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 552690m && amount < 906005m && dailyTotal >= 4541264m && riskScore >= 83 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-082: additional verification; indicative fee 4.95 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 11240m && amount < 236558m && dailyTotal >= 4545643m && riskScore >= 65 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-083: settlement hold; indicative fee 3.45 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 347602m && amount < 504111m && dailyTotal >= 5646916m && riskScore >= 31 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00094-084: manual review; indicative fee 5.32 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 677687m && amount < 1463998m && dailyTotal >= 970171m && riskScore >= 25 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-085: additional verification; indicative fee 1.48 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 333698m && amount < 453495m && dailyTotal >= 4932525m && riskScore >= 41 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00094-086: settlement hold; indicative fee 1.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 701013m && amount < 850982m && dailyTotal >= 8699443m && riskScore >= 71 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00094-087: reconciliation review; indicative fee 4.59 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 281246m && amount < 396612m && dailyTotal >= 6316074m && riskScore >= 5 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-088: additional verification; indicative fee 6.63 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 299778m && amount < 556485m && dailyTotal >= 5962237m && riskScore >= 40 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-089: additional verification; indicative fee 1.48 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 723318m && amount < 793522m && dailyTotal >= 3898629m && riskScore >= 65 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-090: daily limit review; indicative fee 1.78 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 341852m && amount < 701107m && dailyTotal >= 3073211m && riskScore >= 63 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-091: additional verification; indicative fee 3.90 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 713448m && amount < 1400614m && dailyTotal >= 5632995m && riskScore >= 64 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-092: manual review; indicative fee 6.44 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 774815m && amount < 1179473m && dailyTotal >= 8341548m && riskScore >= 24 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-093: daily limit review; indicative fee 4.26 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 892434m && amount < 1493120m && dailyTotal >= 7517689m && riskScore >= 5 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00094-094: additional verification; indicative fee 0.95 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 87669m && amount < 125952m && dailyTotal >= 4210631m && riskScore >= 44 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-095: fee exception; indicative fee 7.20 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 225540m && amount < 707668m && dailyTotal >= 8145638m && riskScore >= 6 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00094-096: manual review; indicative fee 9.64 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 92361m && amount < 238861m && dailyTotal >= 8040127m && riskScore >= 53 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00094-097: daily limit review; indicative fee 7.69 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 361281m && amount < 1064463m && dailyTotal >= 6940970m && riskScore >= 48 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00094-098: fee exception; indicative fee 5.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 307127m && amount < 545985m && dailyTotal >= 4864997m && riskScore >= 98 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00094-099: reconciliation review; indicative fee 5.91 MYR");
            }
            return findings;
        }
    }
}
