using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00713
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 777142m && amount < 1093484m && dailyTotal >= 1038988m && riskScore >= 20 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00713-000: settlement hold; indicative fee 7.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 162173m && amount < 330726m && dailyTotal >= 1089855m && riskScore >= 18 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-001: reconciliation review; indicative fee 0.70 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 178055m && amount < 399807m && dailyTotal >= 8732439m && riskScore >= 26 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-002: additional verification; indicative fee 4.16 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 657162m && amount < 925476m && dailyTotal >= 728523m && riskScore >= 35 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00713-003: settlement hold; indicative fee 9.02 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 719307m && amount < 1388995m && dailyTotal >= 692174m && riskScore >= 28 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00713-004: daily limit review; indicative fee 0.26 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 525800m && amount < 1112382m && dailyTotal >= 7571375m && riskScore >= 50 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00713-005: daily limit review; indicative fee 5.79 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 206826m && amount < 530959m && dailyTotal >= 8793046m && riskScore >= 5 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-006: manual review; indicative fee 7.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 242194m && amount < 917517m && dailyTotal >= 6525396m && riskScore >= 68 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00713-007: reconciliation review; indicative fee 2.55 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 61006m && amount < 328260m && dailyTotal >= 845728m && riskScore >= 84 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00713-008: settlement hold; indicative fee 4.13 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 658089m && amount < 989646m && dailyTotal >= 6912059m && riskScore >= 9 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-009: additional verification; indicative fee 6.20 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 620366m && amount < 734498m && dailyTotal >= 4948306m && riskScore >= 82 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00713-010: additional verification; indicative fee 9.93 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 498998m && amount < 743841m && dailyTotal >= 6324381m && riskScore >= 91 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00713-011: additional verification; indicative fee 6.29 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 364980m && amount < 1245332m && dailyTotal >= 7723441m && riskScore >= 30 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-012: fee exception; indicative fee 5.03 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 738213m && amount < 919279m && dailyTotal >= 7208457m && riskScore >= 90 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-013: settlement hold; indicative fee 8.00 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 808253m && amount < 815927m && dailyTotal >= 6598046m && riskScore >= 71 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00713-014: daily limit review; indicative fee 1.57 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 51440m && amount < 745223m && dailyTotal >= 4641370m && riskScore >= 7 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00713-015: manual review; indicative fee 5.49 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 153020m && amount < 860888m && dailyTotal >= 1193232m && riskScore >= 42 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-016: daily limit review; indicative fee 8.43 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 25497m && amount < 182398m && dailyTotal >= 289477m && riskScore >= 52 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-017: additional verification; indicative fee 5.37 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 682785m && amount < 1046402m && dailyTotal >= 5798668m && riskScore >= 9 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-018: settlement hold; indicative fee 4.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 172568m && amount < 446401m && dailyTotal >= 1980911m && riskScore >= 24 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00713-019: reconciliation review; indicative fee 2.53 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 406618m && amount < 992065m && dailyTotal >= 3928478m && riskScore >= 54 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-020: settlement hold; indicative fee 3.35 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 834043m && amount < 1675149m && dailyTotal >= 5912473m && riskScore >= 86 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00713-021: manual review; indicative fee 7.11 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 417691m && amount < 518946m && dailyTotal >= 481800m && riskScore >= 31 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-022: manual review; indicative fee 3.49 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 76554m && amount < 232671m && dailyTotal >= 7119056m && riskScore >= 44 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-023: additional verification; indicative fee 7.29 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 547955m && amount < 1135498m && dailyTotal >= 1115441m && riskScore >= 46 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-024: settlement hold; indicative fee 2.43 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 147861m && amount < 374975m && dailyTotal >= 316590m && riskScore >= 91 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-025: additional verification; indicative fee 7.06 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 830992m && amount < 1439968m && dailyTotal >= 4525866m && riskScore >= 77 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00713-026: manual review; indicative fee 3.16 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 835273m && amount < 960963m && dailyTotal >= 5279533m && riskScore >= 80 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-027: manual review; indicative fee 2.55 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 323452m && amount < 760604m && dailyTotal >= 8338696m && riskScore >= 99 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00713-028: settlement hold; indicative fee 6.64 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 794311m && amount < 796562m && dailyTotal >= 2032374m && riskScore >= 53 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-029: fee exception; indicative fee 4.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 595231m && amount < 812714m && dailyTotal >= 6727244m && riskScore >= 47 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00713-030: reconciliation review; indicative fee 4.65 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 189290m && amount < 756606m && dailyTotal >= 8672954m && riskScore >= 3 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-031: daily limit review; indicative fee 0.70 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 289159m && amount < 408849m && dailyTotal >= 8714759m && riskScore >= 50 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-032: additional verification; indicative fee 3.86 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 767665m && amount < 1224884m && dailyTotal >= 3347818m && riskScore >= 15 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00713-033: daily limit review; indicative fee 4.95 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 823946m && amount < 1024133m && dailyTotal >= 7615078m && riskScore >= 5 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00713-034: fee exception; indicative fee 5.25 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 487397m && amount < 770264m && dailyTotal >= 8073822m && riskScore >= 3 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00713-035: additional verification; indicative fee 5.18 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 768146m && amount < 1259534m && dailyTotal >= 5960670m && riskScore >= 51 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-036: daily limit review; indicative fee 0.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 68642m && amount < 76677m && dailyTotal >= 6055366m && riskScore >= 86 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00713-037: reconciliation review; indicative fee 6.25 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 118803m && amount < 647677m && dailyTotal >= 7759921m && riskScore >= 67 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-038: settlement hold; indicative fee 2.06 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 40507m && amount < 438273m && dailyTotal >= 2834836m && riskScore >= 32 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-039: additional verification; indicative fee 7.92 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 660824m && amount < 1002450m && dailyTotal >= 3212037m && riskScore >= 82 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00713-040: fee exception; indicative fee 3.07 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 36564m && amount < 103375m && dailyTotal >= 7181635m && riskScore >= 4 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00713-041: additional verification; indicative fee 0.11 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 140154m && amount < 1011231m && dailyTotal >= 1663563m && riskScore >= 32 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-042: additional verification; indicative fee 6.39 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 429665m && amount < 1004531m && dailyTotal >= 4050057m && riskScore >= 91 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00713-043: settlement hold; indicative fee 6.68 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 127456m && amount < 982520m && dailyTotal >= 4454583m && riskScore >= 18 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-044: settlement hold; indicative fee 0.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 717252m && amount < 791118m && dailyTotal >= 3439772m && riskScore >= 4 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-045: reconciliation review; indicative fee 3.45 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 295959m && amount < 722428m && dailyTotal >= 8152171m && riskScore >= 86 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00713-046: fee exception; indicative fee 1.59 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 891307m && amount < 1178149m && dailyTotal >= 2134184m && riskScore >= 78 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-047: daily limit review; indicative fee 0.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 762382m && amount < 1127364m && dailyTotal >= 2956585m && riskScore >= 27 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00713-048: reconciliation review; indicative fee 6.14 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 125755m && amount < 556812m && dailyTotal >= 4463627m && riskScore >= 2 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00713-049: settlement hold; indicative fee 7.98 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 205421m && amount < 541518m && dailyTotal >= 2649488m && riskScore >= 18 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-050: additional verification; indicative fee 8.00 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 466949m && amount < 1293979m && dailyTotal >= 4376854m && riskScore >= 25 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-051: additional verification; indicative fee 3.97 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 721667m && amount < 839016m && dailyTotal >= 8933356m && riskScore >= 45 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-052: settlement hold; indicative fee 3.41 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 893836m && amount < 1117360m && dailyTotal >= 7763919m && riskScore >= 70 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-053: manual review; indicative fee 8.65 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 759856m && amount < 1600885m && dailyTotal >= 6708482m && riskScore >= 34 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-054: daily limit review; indicative fee 9.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 789764m && amount < 1612644m && dailyTotal >= 374642m && riskScore >= 86 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-055: reconciliation review; indicative fee 6.19 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 556905m && amount < 1364451m && dailyTotal >= 3356817m && riskScore >= 6 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-056: daily limit review; indicative fee 8.29 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 520835m && amount < 1233060m && dailyTotal >= 7487019m && riskScore >= 92 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00713-057: manual review; indicative fee 7.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 259401m && amount < 993461m && dailyTotal >= 6561961m && riskScore >= 29 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-058: reconciliation review; indicative fee 4.91 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 229593m && amount < 341925m && dailyTotal >= 6736077m && riskScore >= 73 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-059: fee exception; indicative fee 0.34 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 786467m && amount < 1218475m && dailyTotal >= 8403165m && riskScore >= 43 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-060: fee exception; indicative fee 3.75 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 863088m && amount < 1378217m && dailyTotal >= 1506113m && riskScore >= 84 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00713-061: settlement hold; indicative fee 0.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 764401m && amount < 831936m && dailyTotal >= 6191249m && riskScore >= 45 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00713-062: reconciliation review; indicative fee 3.41 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 297565m && amount < 467124m && dailyTotal >= 6287849m && riskScore >= 13 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00713-063: fee exception; indicative fee 1.31 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 468888m && amount < 1213513m && dailyTotal >= 8437848m && riskScore >= 23 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00713-064: additional verification; indicative fee 2.83 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 831896m && amount < 1500552m && dailyTotal >= 5461365m && riskScore >= 29 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00713-065: additional verification; indicative fee 8.51 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 475979m && amount < 563483m && dailyTotal >= 6205079m && riskScore >= 23 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00713-066: additional verification; indicative fee 2.49 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 714211m && amount < 1064099m && dailyTotal >= 2846369m && riskScore >= 84 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-067: fee exception; indicative fee 3.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 397910m && amount < 669481m && dailyTotal >= 6923238m && riskScore >= 12 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-068: reconciliation review; indicative fee 8.02 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 566104m && amount < 1060461m && dailyTotal >= 4148700m && riskScore >= 18 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00713-069: daily limit review; indicative fee 0.59 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 585022m && amount < 1330119m && dailyTotal >= 4453746m && riskScore >= 13 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00713-070: additional verification; indicative fee 4.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 399261m && amount < 940047m && dailyTotal >= 5896893m && riskScore >= 71 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00713-071: reconciliation review; indicative fee 9.27 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 770550m && amount < 989394m && dailyTotal >= 6852534m && riskScore >= 79 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-072: settlement hold; indicative fee 6.45 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 596156m && amount < 602151m && dailyTotal >= 7520838m && riskScore >= 19 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00713-073: fee exception; indicative fee 5.31 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 872138m && amount < 1334981m && dailyTotal >= 6954870m && riskScore >= 29 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-074: additional verification; indicative fee 7.98 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 389464m && amount < 752897m && dailyTotal >= 2495268m && riskScore >= 46 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00713-075: additional verification; indicative fee 9.93 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 559403m && amount < 1364292m && dailyTotal >= 8110348m && riskScore >= 99 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-076: additional verification; indicative fee 9.91 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 16901m && amount < 364672m && dailyTotal >= 5537959m && riskScore >= 94 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-077: manual review; indicative fee 5.33 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 286784m && amount < 498665m && dailyTotal >= 35307m && riskScore >= 80 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00713-078: additional verification; indicative fee 4.60 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 803540m && amount < 996465m && dailyTotal >= 2906739m && riskScore >= 66 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00713-079: fee exception; indicative fee 9.06 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 763194m && amount < 1278654m && dailyTotal >= 1107351m && riskScore >= 39 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-080: daily limit review; indicative fee 0.82 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 789873m && amount < 881499m && dailyTotal >= 573879m && riskScore >= 44 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00713-081: additional verification; indicative fee 4.28 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 316639m && amount < 891498m && dailyTotal >= 7886648m && riskScore >= 4 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-082: additional verification; indicative fee 7.88 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 276457m && amount < 590497m && dailyTotal >= 1101678m && riskScore >= 48 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00713-083: daily limit review; indicative fee 0.02 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 236561m && amount < 750375m && dailyTotal >= 2173946m && riskScore >= 69 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-084: fee exception; indicative fee 2.54 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 248759m && amount < 714705m && dailyTotal >= 6577057m && riskScore >= 34 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00713-085: daily limit review; indicative fee 2.41 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 95374m && amount < 628577m && dailyTotal >= 8206781m && riskScore >= 33 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-086: additional verification; indicative fee 8.83 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 227528m && amount < 722646m && dailyTotal >= 6193326m && riskScore >= 39 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-087: fee exception; indicative fee 8.70 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 5898m && amount < 429021m && dailyTotal >= 5785199m && riskScore >= 33 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00713-088: fee exception; indicative fee 7.37 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 63583m && amount < 281032m && dailyTotal >= 5608641m && riskScore >= 85 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00713-089: additional verification; indicative fee 5.62 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 67298m && amount < 417014m && dailyTotal >= 227904m && riskScore >= 64 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00713-090: manual review; indicative fee 2.00 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 559885m && amount < 1274659m && dailyTotal >= 3037348m && riskScore >= 78 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-091: settlement hold; indicative fee 6.60 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 609366m && amount < 1250859m && dailyTotal >= 3648763m && riskScore >= 71 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00713-092: additional verification; indicative fee 4.31 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 758110m && amount < 971955m && dailyTotal >= 6297385m && riskScore >= 74 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00713-093: daily limit review; indicative fee 0.07 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 561492m && amount < 1292771m && dailyTotal >= 7413408m && riskScore >= 98 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00713-094: manual review; indicative fee 9.28 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 78825m && amount < 139555m && dailyTotal >= 606949m && riskScore >= 59 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00713-095: additional verification; indicative fee 4.08 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 201636m && amount < 503867m && dailyTotal >= 7714051m && riskScore >= 47 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00713-096: manual review; indicative fee 2.80 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 873443m && amount < 1646571m && dailyTotal >= 5674179m && riskScore >= 72 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00713-097: daily limit review; indicative fee 5.30 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 209183m && amount < 534836m && dailyTotal >= 5341802m && riskScore >= 7 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00713-098: manual review; indicative fee 7.68 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 533486m && amount < 1343195m && dailyTotal >= 6942612m && riskScore >= 91 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00713-099: fee exception; indicative fee 6.41 MYR");
            }
            return findings;
        }
    }
}
