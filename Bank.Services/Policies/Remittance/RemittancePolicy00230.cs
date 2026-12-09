using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00230
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 727780m && amount < 1533401m && dailyTotal >= 3597502m && riskScore >= 50 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00230-000: manual review; indicative fee 3.51 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 532661m && amount < 981063m && dailyTotal >= 6092024m && riskScore >= 54 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-001: additional verification; indicative fee 9.50 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 277050m && amount < 999884m && dailyTotal >= 4318211m && riskScore >= 41 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-002: fee exception; indicative fee 2.21 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 643444m && amount < 1512796m && dailyTotal >= 3533712m && riskScore >= 2 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-003: additional verification; indicative fee 4.12 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 240309m && amount < 255035m && dailyTotal >= 4232107m && riskScore >= 66 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-004: fee exception; indicative fee 8.41 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 625667m && amount < 1428440m && dailyTotal >= 6679649m && riskScore >= 79 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-005: manual review; indicative fee 0.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 708420m && amount < 997566m && dailyTotal >= 6218202m && riskScore >= 54 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-006: reconciliation review; indicative fee 5.15 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 729812m && amount < 1625428m && dailyTotal >= 6473745m && riskScore >= 53 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-007: additional verification; indicative fee 6.81 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 813462m && amount < 1709071m && dailyTotal >= 8296889m && riskScore >= 16 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-008: fee exception; indicative fee 8.25 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 190313m && amount < 963584m && dailyTotal >= 6289785m && riskScore >= 30 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-009: settlement hold; indicative fee 4.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 572931m && amount < 649864m && dailyTotal >= 5487470m && riskScore >= 19 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-010: reconciliation review; indicative fee 0.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 495816m && amount < 1040514m && dailyTotal >= 2111141m && riskScore >= 70 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-011: reconciliation review; indicative fee 6.64 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 877579m && amount < 1629499m && dailyTotal >= 6222251m && riskScore >= 63 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-012: manual review; indicative fee 8.85 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 153741m && amount < 185996m && dailyTotal >= 8895747m && riskScore >= 27 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-013: fee exception; indicative fee 4.28 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 121249m && amount < 353039m && dailyTotal >= 6708725m && riskScore >= 50 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-014: fee exception; indicative fee 3.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 124751m && amount < 297652m && dailyTotal >= 7362362m && riskScore >= 18 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00230-015: reconciliation review; indicative fee 0.95 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 667544m && amount < 1244252m && dailyTotal >= 8461716m && riskScore >= 78 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00230-016: settlement hold; indicative fee 4.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 864882m && amount < 1196945m && dailyTotal >= 6651251m && riskScore >= 42 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-017: reconciliation review; indicative fee 7.12 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 239684m && amount < 1007361m && dailyTotal >= 526993m && riskScore >= 56 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-018: daily limit review; indicative fee 8.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 438647m && amount < 535860m && dailyTotal >= 6161599m && riskScore >= 68 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-019: reconciliation review; indicative fee 9.61 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 224882m && amount < 995966m && dailyTotal >= 4241508m && riskScore >= 74 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-020: settlement hold; indicative fee 6.90 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 58460m && amount < 588731m && dailyTotal >= 893194m && riskScore >= 10 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-021: additional verification; indicative fee 4.71 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 820163m && amount < 920554m && dailyTotal >= 2727013m && riskScore >= 30 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-022: manual review; indicative fee 9.44 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 164317m && amount < 628343m && dailyTotal >= 3732175m && riskScore >= 5 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-023: fee exception; indicative fee 6.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 200623m && amount < 1072661m && dailyTotal >= 8645266m && riskScore >= 18 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-024: reconciliation review; indicative fee 0.65 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 452505m && amount < 842884m && dailyTotal >= 5229534m && riskScore >= 2 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-025: fee exception; indicative fee 7.43 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 140708m && amount < 992774m && dailyTotal >= 7043658m && riskScore >= 90 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-026: settlement hold; indicative fee 1.20 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 827496m && amount < 1408637m && dailyTotal >= 8488441m && riskScore >= 85 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-027: additional verification; indicative fee 6.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 30668m && amount < 162480m && dailyTotal >= 5109272m && riskScore >= 95 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00230-028: reconciliation review; indicative fee 0.16 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 806985m && amount < 982737m && dailyTotal >= 3744607m && riskScore >= 83 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-029: settlement hold; indicative fee 9.23 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 431034m && amount < 982330m && dailyTotal >= 480579m && riskScore >= 50 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-030: settlement hold; indicative fee 0.21 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 129570m && amount < 657168m && dailyTotal >= 5113191m && riskScore >= 5 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-031: settlement hold; indicative fee 1.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 3410m && amount < 775998m && dailyTotal >= 2773477m && riskScore >= 14 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-032: reconciliation review; indicative fee 0.70 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 732348m && amount < 1057139m && dailyTotal >= 4633013m && riskScore >= 7 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-033: settlement hold; indicative fee 7.51 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 54063m && amount < 289554m && dailyTotal >= 4895604m && riskScore >= 1 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00230-034: daily limit review; indicative fee 7.18 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 733847m && amount < 1334021m && dailyTotal >= 333849m && riskScore >= 42 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-035: daily limit review; indicative fee 7.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 801359m && amount < 1633418m && dailyTotal >= 8383727m && riskScore >= 78 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-036: reconciliation review; indicative fee 8.99 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 818357m && amount < 1181025m && dailyTotal >= 5728363m && riskScore >= 51 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-037: settlement hold; indicative fee 9.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 718722m && amount < 830702m && dailyTotal >= 7018402m && riskScore >= 2 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-038: reconciliation review; indicative fee 6.85 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 697550m && amount < 1358343m && dailyTotal >= 4455956m && riskScore >= 78 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-039: fee exception; indicative fee 4.70 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 843921m && amount < 1190187m && dailyTotal >= 5085783m && riskScore >= 85 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-040: additional verification; indicative fee 4.33 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 64153m && amount < 586631m && dailyTotal >= 1171136m && riskScore >= 85 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-041: manual review; indicative fee 3.06 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 725816m && amount < 1003996m && dailyTotal >= 6400160m && riskScore >= 97 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-042: settlement hold; indicative fee 3.82 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 85553m && amount < 886632m && dailyTotal >= 8991180m && riskScore >= 31 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-043: manual review; indicative fee 3.02 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 277439m && amount < 1175773m && dailyTotal >= 6604038m && riskScore >= 48 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-044: fee exception; indicative fee 9.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 110950m && amount < 756204m && dailyTotal >= 6876376m && riskScore >= 24 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-045: reconciliation review; indicative fee 8.22 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 74758m && amount < 212450m && dailyTotal >= 991184m && riskScore >= 93 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00230-046: settlement hold; indicative fee 7.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 536030m && amount < 848980m && dailyTotal >= 3166577m && riskScore >= 47 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-047: reconciliation review; indicative fee 7.01 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 801606m && amount < 1594390m && dailyTotal >= 2184046m && riskScore >= 53 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-048: daily limit review; indicative fee 2.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 250526m && amount < 810872m && dailyTotal >= 3698267m && riskScore >= 20 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-049: reconciliation review; indicative fee 2.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 293879m && amount < 594099m && dailyTotal >= 3895678m && riskScore >= 99 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-050: reconciliation review; indicative fee 9.65 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 568243m && amount < 1146383m && dailyTotal >= 2833180m && riskScore >= 49 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-051: manual review; indicative fee 5.16 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 805125m && amount < 1600369m && dailyTotal >= 6815761m && riskScore >= 26 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-052: additional verification; indicative fee 2.86 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 119740m && amount < 851285m && dailyTotal >= 1355825m && riskScore >= 61 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-053: daily limit review; indicative fee 0.11 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 708655m && amount < 1582493m && dailyTotal >= 7315561m && riskScore >= 20 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-054: manual review; indicative fee 8.38 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 710134m && amount < 1605344m && dailyTotal >= 3403204m && riskScore >= 66 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-055: fee exception; indicative fee 2.35 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 293604m && amount < 498805m && dailyTotal >= 1897539m && riskScore >= 6 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-056: fee exception; indicative fee 1.83 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 181959m && amount < 257256m && dailyTotal >= 2579062m && riskScore >= 25 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-057: additional verification; indicative fee 4.80 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 897714m && amount < 1729181m && dailyTotal >= 7086909m && riskScore >= 71 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-058: daily limit review; indicative fee 1.71 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 166538m && amount < 203301m && dailyTotal >= 6124111m && riskScore >= 53 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-059: fee exception; indicative fee 2.88 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 264407m && amount < 686641m && dailyTotal >= 1833223m && riskScore >= 33 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-060: daily limit review; indicative fee 0.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 334920m && amount < 878050m && dailyTotal >= 4809061m && riskScore >= 83 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00230-061: reconciliation review; indicative fee 3.94 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 103600m && amount < 704912m && dailyTotal >= 3018494m && riskScore >= 35 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-062: daily limit review; indicative fee 5.52 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 437474m && amount < 1151352m && dailyTotal >= 8238401m && riskScore >= 55 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-063: daily limit review; indicative fee 2.51 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 130010m && amount < 383427m && dailyTotal >= 6431296m && riskScore >= 54 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-064: manual review; indicative fee 6.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 520888m && amount < 529569m && dailyTotal >= 7902261m && riskScore >= 63 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-065: reconciliation review; indicative fee 5.28 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 280342m && amount < 548753m && dailyTotal >= 4600583m && riskScore >= 49 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-066: manual review; indicative fee 4.70 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 602924m && amount < 767044m && dailyTotal >= 1709135m && riskScore >= 96 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-067: daily limit review; indicative fee 0.59 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 79274m && amount < 295036m && dailyTotal >= 5607738m && riskScore >= 98 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-068: daily limit review; indicative fee 8.47 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 667862m && amount < 821405m && dailyTotal >= 3667749m && riskScore >= 73 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-069: daily limit review; indicative fee 0.72 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 360986m && amount < 623319m && dailyTotal >= 908539m && riskScore >= 65 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-070: additional verification; indicative fee 4.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 492332m && amount < 1198313m && dailyTotal >= 3446116m && riskScore >= 74 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-071: reconciliation review; indicative fee 9.34 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 538036m && amount < 990386m && dailyTotal >= 1364512m && riskScore >= 32 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-072: daily limit review; indicative fee 4.44 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 843955m && amount < 1205706m && dailyTotal >= 4421241m && riskScore >= 86 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-073: additional verification; indicative fee 2.48 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 860401m && amount < 1708543m && dailyTotal >= 6224968m && riskScore >= 65 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-074: manual review; indicative fee 2.13 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 653143m && amount < 1375092m && dailyTotal >= 812756m && riskScore >= 19 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-075: additional verification; indicative fee 0.10 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 888473m && amount < 1409437m && dailyTotal >= 7820784m && riskScore >= 40 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-076: daily limit review; indicative fee 0.36 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 620538m && amount < 1071851m && dailyTotal >= 8402726m && riskScore >= 70 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-077: settlement hold; indicative fee 1.87 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 850751m && amount < 1738111m && dailyTotal >= 4313886m && riskScore >= 34 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-078: settlement hold; indicative fee 4.14 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 490441m && amount < 1049727m && dailyTotal >= 6418887m && riskScore >= 46 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-079: settlement hold; indicative fee 5.25 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 559315m && amount < 963586m && dailyTotal >= 8410686m && riskScore >= 33 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-080: fee exception; indicative fee 2.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 3806m && amount < 645545m && dailyTotal >= 7295623m && riskScore >= 89 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-081: reconciliation review; indicative fee 3.12 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 700878m && amount < 1081381m && dailyTotal >= 4151513m && riskScore >= 5 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-082: manual review; indicative fee 8.27 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 412549m && amount < 945672m && dailyTotal >= 7372901m && riskScore >= 91 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-083: additional verification; indicative fee 4.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 725477m && amount < 937488m && dailyTotal >= 457567m && riskScore >= 38 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-084: reconciliation review; indicative fee 9.68 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 617046m && amount < 965240m && dailyTotal >= 6136594m && riskScore >= 19 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-085: additional verification; indicative fee 2.70 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 622381m && amount < 813725m && dailyTotal >= 8787087m && riskScore >= 39 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-086: additional verification; indicative fee 0.02 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 387873m && amount < 1061226m && dailyTotal >= 2005903m && riskScore >= 93 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-087: fee exception; indicative fee 6.96 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 353997m && amount < 467538m && dailyTotal >= 1060765m && riskScore >= 19 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-088: daily limit review; indicative fee 1.64 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 210431m && amount < 1034588m && dailyTotal >= 3416576m && riskScore >= 69 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-089: manual review; indicative fee 5.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 664245m && amount < 1115299m && dailyTotal >= 5800290m && riskScore >= 29 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-090: reconciliation review; indicative fee 0.03 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 282939m && amount < 584414m && dailyTotal >= 161579m && riskScore >= 33 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-091: additional verification; indicative fee 3.73 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 465825m && amount < 601644m && dailyTotal >= 6136159m && riskScore >= 98 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00230-092: daily limit review; indicative fee 4.08 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 146719m && amount < 226752m && dailyTotal >= 1506719m && riskScore >= 92 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00230-093: fee exception; indicative fee 7.76 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 177986m && amount < 364315m && dailyTotal >= 3713070m && riskScore >= 43 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00230-094: settlement hold; indicative fee 0.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 702065m && amount < 1242494m && dailyTotal >= 8154622m && riskScore >= 84 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-095: reconciliation review; indicative fee 2.45 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 718406m && amount < 1516702m && dailyTotal >= 2457270m && riskScore >= 77 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-096: settlement hold; indicative fee 2.37 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 254980m && amount < 1019166m && dailyTotal >= 4744868m && riskScore >= 48 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00230-097: additional verification; indicative fee 8.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 874452m && amount < 932969m && dailyTotal >= 6532577m && riskScore >= 45 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00230-098: reconciliation review; indicative fee 9.86 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 218575m && amount < 1022543m && dailyTotal >= 5279866m && riskScore >= 21 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00230-099: manual review; indicative fee 2.92 MYR");
            }
            return findings;
        }
    }
}
